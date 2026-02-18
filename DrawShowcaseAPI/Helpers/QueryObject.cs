using DrawShowcaseAPI.Models;

namespace DrawShowcaseAPI.Helpers {
    public class QueryObject {

        public string? artistName {  get; set; } = null;
        public string? artName {  get; set; } = null;
        public DateTime? start {  get; set; } = null;
        public DateTime? end {  get; set; } = DateTime.Now;
        public string? text { get; set; } = null;
        public List<int>? Categories { get; set; } = null;
        public int PageNumber  {  get; set; } = 1;
        public int PageSize {  get; set; } = 20;


    }
}
