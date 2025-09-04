using HPCAA.Models;
using System.Collections.Generic;

namespace HPCAA.ViewModels
{
    public class HomeIndexViewModel
    {
        // Initialize lists to empty so Model.Sliders, Model.UpcomingEvents, and Model.FAQs
        // are never null in the view
        public List<SliderImage> Sliders { get; set; } = new List<SliderImage>();
        public List<Event> UpcomingEvents { get; set; } = new List<Event>();
        public List<FAQ> FAQs { get; set; } = new List<FAQ>();
    }
}
