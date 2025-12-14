using tp_TODO.Enums;

namespace tp_TODO.ViewModels
{
    public class TodoEditVm
    {
        public string Title { get; set; }
        public string Desc { get; set; }
        public DateTime DateLimit { get; set; }
        public State State { get; set; }
    }
}
