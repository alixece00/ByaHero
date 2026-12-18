namespace ByaHero.WebAPI.Services
{
    public static class GeoDistance
    {
        private const double EarthRadiusMeters = 6371000;

        public static double CalculateMeters(
            double latitude1,
            double longitude1,
            double latitude2,
            double longitude2)
        {
            double dLat = ToRadians(latitude2 - latitude1);
            double dLon = ToRadians(longitude2 - longitude1);

            double lat1 = ToRadians(latitude1);
            double lat2 = ToRadians(latitude2);

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1) * Math.Cos(lat2) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            a = Math.Clamp(a, 0, 1);

            double c = 2 * Math.Atan2(
                Math.Sqrt(a),
                Math.Sqrt(1 - a));

            return EarthRadiusMeters * c;
        }

        public static bool IsValidCoordinate(
            double latitude,
            double longitude)
        {
            return double.IsFinite(latitude) &&
                   double.IsFinite(longitude) &&
                   latitude >= -90 &&
                   latitude <= 90 &&
                   longitude >= -180 &&
                   longitude <= 180;
        }

        private static double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }
    }
}