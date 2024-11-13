using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc;

namespace ABM_ProyectoMultimedia2024.Helpers
{
    public static class ModelStateExtensions
    {
        public static JsonResult JsonValidation(this ModelStateDictionary state)
        {
            var errors = new
            {
                Tag = "ValidationError",
                State = state.Where(e => e.Value.Errors.Count > 0)
                             .Select(e => new
                             {
                                 Name = e.Key,
                                 Errors = e.Value.Errors
                                             .Select(x => x.ErrorMessage)
                                             .Concat(e.Value.Errors
                                                         .Where(x => x.Exception != null)
                                                         .Select(x => x.Exception.Message))
                             })
            };

            return new JsonResult(errors);
        }
    }

}
