namespace customerAccountingAppServer.Classes.databaseTables
{
    public class UkResponseDto
    {
        public int RequestId { get; set; }

        public int UkDecision { get; set; }

        public string? Comment { get; set; }

        public string? UkWorkComment { get; set; }
    }
}
