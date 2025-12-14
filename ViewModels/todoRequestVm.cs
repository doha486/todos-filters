using System.ComponentModel.DataAnnotations;
using tp_TODO.Enums;

namespace tp_TODO.ViewModels
{
    public class AddTodoVm
    {
        internal State state;

        [Required(ErrorMessage = "titre est obligatoire")]
        public string title { get; set; }

        [MaxLength(200, ErrorMessage = "la description ne doit pas depasser 200 caractere")]
        public string? desc { get; set; }



        [Required(ErrorMessage = "la date limite est obligatoire")]
        [DataType(DataType.Date)]
        public DateTime dateLimit { get; set; }
    }
}