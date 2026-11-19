namespace customerAccountingAppServer.Classes.databaseTables
{
    public class RequestCommentDto
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public string AuthorSide { get; set; } = "";
        public string CommentType { get; set; } = "";
        public string Comment { get; set; } = "";
        public DateTime CreatedAt { get; set; }

        public int? StatusBefore { get; set; }
        public int? StatusAfter { get; set; }

        public string? StatusBeforeName { get; set; }
        public string? StatusAfterName { get; set; }
    }
}
