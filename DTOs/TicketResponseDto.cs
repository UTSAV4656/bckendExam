namespace Support_Ticket_Management.DTOs
{
    public class TicketResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public UserResponseDto Created_By { get; set; }
        public UserResponseDto? Assigned_To { get; set; }
        public DateTime Created_At { get; set; }
    }

    public class CreateTicketDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; }
    }

    public class AssignTicketDto
    {
        public int Assigned_To { get; set; }
    }

    public class UpdateStatusDto
    {
        public string Status { get; set; }
    }
}
