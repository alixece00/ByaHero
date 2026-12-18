
using System;
using NUnit.Framework;
using ByaHero.WebAPI.DTOs;
using ByaHero.WebAPI.Services;

namespace ByaHero.Tests
{
    [TestFixture]
    public class GeofenceServiceTests
    {
        private GeofenceService _service = null!;

        [SetUp]
        public void Setup()
        {
            _service = new GeofenceService();
        }

        private GeofenceRequestDto CreateRequest()
        {
            return new GeofenceRequestDto
            {
                CurrentLatitude = 14.6000,
                CurrentLongitude = 120.9850,
                DestinationLatitude = 14.5995,
                DestinationLongitude = 120.9842,
                RadiusMeters = 500,
                SoundEnabled = true,
                VibrationEnabled = true,
                AverageSpeedKph = 15
            };
        }

        [Test]
        public void InsideGeofence_TriggersAlarm()
        {
            var request = CreateRequest();

            var result = _service.CheckGeofence(request);

            Assert.That(result.IsInsideGeofence, Is.True);
            Assert.That(result.ShouldTriggerAlarm, Is.True);
            Assert.That(result.DistanceMeters, Is.LessThan(500));
        }

        [Test]
        public void OutsideGeofence_DoesNotTriggerAlarm()
        {
            var request = CreateRequest();
            request.CurrentLatitude = 14.6100;
            request.CurrentLongitude = 121.0000;

            var result = _service.CheckGeofence(request);

            Assert.That(result.IsInsideGeofence, Is.False);
            Assert.That(result.ShouldTriggerAlarm, Is.False);
            Assert.That(result.TriggerSound, Is.False);
            Assert.That(result.TriggerVibration, Is.False);
            Assert.That(result.DistanceMeters, Is.GreaterThan(500));
        }

        [Test]
        public void SoundOnly_TriggersSound()
        {
            var request = CreateRequest();
            request.SoundEnabled = true;
            request.VibrationEnabled = false;

            var result = _service.CheckGeofence(request);

            Assert.That(result.TriggerSound, Is.True);
            Assert.That(result.TriggerVibration, Is.False);
        }

        [Test]
        public void VibrationOnly_TriggersVibration()
        {
            var request = CreateRequest();
            request.SoundEnabled = false;
            request.VibrationEnabled = true;

            var result = _service.CheckGeofence(request);

            Assert.That(result.TriggerSound, Is.False);
            Assert.That(result.TriggerVibration, Is.True);
        }

        [Test]
        public void BothEnabled_TriggersBoth()
        {
            var request = CreateRequest();

            var result = _service.CheckGeofence(request);

            Assert.That(result.TriggerSound, Is.True);
            Assert.That(result.TriggerVibration, Is.True);
        }

        [Test]
        public void BothDisabled_ThrowsException()
        {
            var request = CreateRequest();
            request.SoundEnabled = false;
            request.VibrationEnabled = false;

            Assert.Throws<ArgumentException>(() =>
                _service.CheckGeofence(request));
        }

        [Test]
        public void MissingCoordinates_ThrowsException()
        {
            var request = CreateRequest();
            request.CurrentLatitude = null;

            Assert.Throws<ArgumentException>(() =>
                _service.CheckGeofence(request));
        }

        [TestCase(91, 120)]
        [TestCase(-91, 120)]
        [TestCase(14, 181)]
        [TestCase(14, -181)]
        public void InvalidCoordinates_ThrowsException(
            double latitude, double longitude)
        {
            var request = CreateRequest();
            request.CurrentLatitude = latitude;
            request.CurrentLongitude = longitude;

            Assert.Throws<ArgumentException>(() =>
                _service.CheckGeofence(request));
        }

        [TestCase(200)]
        [TestCase(500)]
        [TestCase(1000)]
        [TestCase(2000)]
        public void ValidRadius_IsAccepted(double radius)
        {
            var request = CreateRequest();
            request.RadiusMeters = radius;

            var result = _service.CheckGeofence(request);

            Assert.That(result.RadiusMeters, Is.EqualTo(radius));
        }

        [TestCase(0)]
        [TestCase(-500)]
        [TestCase(300)]
        [TestCase(3000)]
        public void InvalidRadius_ThrowsException(double radius)
        {
            var request = CreateRequest();
            request.RadiusMeters = radius;

            Assert.Throws<ArgumentException>(() =>
                _service.CheckGeofence(request));
        }

        [TestCase(0)]
        [TestCase(-10)]
        [TestCase(121)]
        public void InvalidSpeed_ThrowsException(double speed)
        {
            var request = CreateRequest();
            request.AverageSpeedKph = speed;

            Assert.Throws<ArgumentException>(() =>
                _service.CheckGeofence(request));
        }

        [Test]
        public void SameLocation_ReturnsZeroDistance()
        {
            var request = CreateRequest();
            request.CurrentLatitude = request.DestinationLatitude;
            request.CurrentLongitude = request.DestinationLongitude;

            var result = _service.CheckGeofence(request);

            Assert.That(result.DistanceMeters, Is.EqualTo(0));
            Assert.That(result.EstimatedTravelMinutes, Is.EqualTo(0));
            Assert.That(result.IsInsideGeofence, Is.True);
        }

        [Test]
        public void EstimatedTravelTime_IsCalculated()
        {
            var request = CreateRequest();

            var result = _service.CheckGeofence(request);

            double expectedMinutes =
                result.DistanceMeters / 1000.0 /
                request.AverageSpeedKph * 60;

            Assert.That(result.EstimatedTravelMinutes,
                Is.EqualTo(expectedMinutes).Within(0.01));
        }

        [Test]
        public void TargetArrivalTime_ReturnsSuggestedLeaveTime()
        {
            var request = CreateRequest();
            request.TargetArrivalTime =
                DateTimeOffset.UtcNow.AddHours(1);

            var result = _service.CheckGeofence(request);

            Assert.That(result.SuggestedLeaveTime, Is.Not.Null);
            Assert.That(result.SuggestedLeaveTime.Value,
                Is.LessThan(request.TargetArrivalTime.Value));

            double difference =
                (request.TargetArrivalTime.Value -
                 result.SuggestedLeaveTime.Value).TotalMinutes;

            Assert.That(difference,
                Is.EqualTo(result.EstimatedTravelMinutes)
                  .Within(0.01));
        }

        [Test]
        public void NoTargetArrivalTime_ReturnsNullLeaveTime()
        {
            var request = CreateRequest();

            var result = _service.CheckGeofence(request);

            Assert.That(result.SuggestedLeaveTime, Is.Null);
        }
    }
}
