using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace Smartstore.Web.Framework.Persian;

/// <summary>
/// Registers <see cref="DateTimeBinder"/> for <see cref="DateTime"/> and <see cref="DateTime"/>? model types.
/// </summary>
public class PersianDateTimeModelBinderProvider : IModelBinderProvider
{
    public IModelBinder GetBinder(ModelBinderProviderContext context)
    {
        Guard.NotNull(context, nameof(context));

        if (context.Metadata.ModelType == typeof(DateTime) || context.Metadata.ModelType == typeof(DateTime?))
        {
            return new BinderTypeModelBinder(typeof(DateTimeBinder));
        }

        return null;
    }
}

/// <summary>
/// Binds Persian formatted date strings to <see cref="DateTime"/> and falls back to the
/// current culture for non-Persian requests.
/// </summary>
public class DateTimeBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        Guard.NotNull(bindingContext, nameof(bindingContext));

        var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valueResult == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);

        var attemptedValue = valueResult.FirstValue;
        if (string.IsNullOrWhiteSpace(attemptedValue))
        {
            if (bindingContext.ModelMetadata.IsNullableValueType)
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }

            return Task.CompletedTask;
        }

        if (PersianCulture.IsPersianCulture())
        {
            var converted = PersianDateExtensionMethods.ConvertDateTime(attemptedValue);
            if (converted.HasValue)
            {
                bindingContext.Result = ModelBindingResult.Success(converted.Value);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "A valid Date or Date and Time must be entered.");
            }

            return Task.CompletedTask;
        }

        if (DateTime.TryParse(attemptedValue, CultureInfo.CurrentCulture, DateTimeStyles.None, out var dateTime))
        {
            bindingContext.Result = ModelBindingResult.Success(dateTime);
        }
        else
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "A valid Date or Date and Time must be entered.");
        }

        return Task.CompletedTask;
    }
}
