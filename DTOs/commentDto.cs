namespace Support_Ticket_Management.DTOs
{
    public class CreateCommentDto
    {
        public string Comment { get; set; }
    }

    public class UpdateCommentDto
    {
        public string Comment { get; set; }
    }

    public class CommentResponseDto
    {
        public int Id { get; set; }
        public string Comment { get; set; }
        public DateTime? Created_At { get; set; }

        public UserResponseDto User { get; set; }
    }
}
