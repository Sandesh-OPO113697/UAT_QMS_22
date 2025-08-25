namespace QMS.Models
{
    public class RCARequest
    {
        public int value { get; set; }       // from label data-value
        public string text { get; set; }        // from label text
        public string controllable { get; set; } // Yes/No
    }
    public class RCAOption
    {
        public string Value { get; set; }
        public string Text { get; set; }
    }
}
