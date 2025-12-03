using Project.Entities.Enums;
using System.ComponentModel.DataAnnotations;



namespace Project.Validator.Models.ResoponseModels.Categories
{
    public class CategoryResponseModel
    {
        public string CategoryName { get; set; }
        public DataStatus Status { get; set; }
    }
}
