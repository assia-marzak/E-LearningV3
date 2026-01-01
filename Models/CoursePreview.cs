namespace E_LearningV3.Models
{
    public class CoursePreview
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        // ImageBase is a path without extension, e.g. /images/home/course1
        public string ImageBase { get; set; } = string.Empty;
        // Legacy single URL (kept for compatibility)
        public string ImageUrl { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public double Rating { get; set; }
    }
}