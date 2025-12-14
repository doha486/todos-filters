using tp_TODO.Enums;

namespace tp_TODO.Models
{
    public class Todo
    {
        public string Title { get; set; }
        public string Desc { get; set; }
        public DateTime DateLimit { get; set; }
        public State State { get; set; }
    }
}
