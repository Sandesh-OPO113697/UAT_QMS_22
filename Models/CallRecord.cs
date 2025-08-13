namespace QMS.Models
{
    public class CallRecord
    {
        public double ID { get; set; }
        public string AgentId { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string CallDuration { get; set; }
        public string SourcePath { get; set; }
        public string NewPath { get; set; }
        public string CPath { get; set; }
        public string CONNID { get; set; }
    }
}
