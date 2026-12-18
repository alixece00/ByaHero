namespace ByaHero.Models
{
    public class OfflineModel 
    {
        public string Version { get; set; } = string.Empty; 
      
        public DateTime? LastUpdated { get; set; }

        public string? Description { get; set; }

        public List<District> Districts { get; set; } = new(); 

        public List<Place> Places { get; set; } = new();

        public List<ByaHero.Models.Route> Routes { get; set; } = new(); 
    
        public List<Stop> Stops { get; set; } = new(); 

        public List<Trip> Trips { get; set; } = new(); 
        
        public List<TripStop> TripStops { get; set; } = new(); 

        public List<RouteShape> RouteShapes { get; set; } = new();  
      
        public List<Signage> Signages { get; set; } = new(); 
    }
}

