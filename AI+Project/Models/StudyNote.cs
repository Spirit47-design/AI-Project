namespace AI_Project.Models
{
    public class StudyNote
    {
        public int Id {  get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string RawContent {  get; set; } = string.Empty;

        public string? Summary {  get; set; } 
    }

    public record CreateNoteRequest(string CourseCode, string Title, string RawContent);
    public record CreateNoteResponse(int NoteID, string Summary, bool UsedMockAi);
}
