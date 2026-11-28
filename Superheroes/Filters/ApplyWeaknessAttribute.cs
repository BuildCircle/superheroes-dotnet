using Microsoft.AspNetCore.Mvc.Filters;
using Superheroes.Model;

namespace Superheroes.Filters
{
    internal class ApplyWeaknessAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var battle = context.ActionArguments.Values.OfType<Battle>().Single();

            if (battle.Hero.Weakness != battle.Villain.Name)
            {
                return;
            }

            battle.Hero.Score--;
        }
    }
}
