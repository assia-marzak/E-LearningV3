using System.Collections.Generic;

namespace E_LearningV3.Models
{
    public class HomeViewModel
    {
        public List<Testimonial> Testimonials { get; set; } = new();
        public List<CoursePreview> Courses { get; set; } = new();
    }
}