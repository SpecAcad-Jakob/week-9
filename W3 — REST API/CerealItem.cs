using System.Data;

namespace W3_REST_API {
    public record CerealItem {
        //  public int Id { get; set; }
        public string? name {  get; set; }
        public string? mfr { get; set; }
        public string? type { get; set; }
        public int? calories { get; set; }
        public int? protein { get; set; }
        public int? fat {  get; set; }
        public int? sodium { get; set; }
        public float? fiber { get; set; }
        public float? carbo { get; set; }
        public int? sugars { get; set; }
        public int? potass { get; set; }
        public int? vitamins { get; set; }
        public int? shelf { get; set; }
        public float? weight { get; set; }
        public float? cups { get; set; }
        public string? rating { get; set; } 
    }
}
