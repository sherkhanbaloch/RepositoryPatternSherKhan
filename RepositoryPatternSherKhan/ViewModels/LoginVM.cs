using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RepositoryPatternSherKhan.ViewModels
{
    public class LoginVM
    {
        public string UserName { get; set; }
        
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
