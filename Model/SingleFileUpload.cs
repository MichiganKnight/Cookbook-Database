using System.ComponentModel.DataAnnotations;

namespace CookbookDatabase.Model
{
    /// <summary>
    /// Single File Upload Object
    /// </summary>
    public class SingleFileUpload
    {
        [Required(ErrorMessage = "Recipe Name is Required - Please Enter a Recipe Name")]
        [Display(Name = "Recipe Name")]
        public string RecipeName { get; set; }
        
        [Required(ErrorMessage = "Recipe Image is Required - Please Select a Recipe Image")]
        [Display(Name = "File Upload")]
        public IFormFile FormFile { get; set; }
    }
}