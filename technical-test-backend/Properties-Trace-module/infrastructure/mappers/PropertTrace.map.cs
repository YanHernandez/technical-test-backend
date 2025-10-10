namespace Module.PropertiesTrace;

public class PropertyTraceMap
{
    public static PropertyTraceModel ToModel(PropertyTrace propertyTrace)
    {
        return new PropertyTraceModel
        {
            IdPropertyTrace = propertyTrace.IdPropertyTrace,
            DateSale = propertyTrace.DateSale,
            Name = propertyTrace.Name,
            Value = propertyTrace.Value,
            Tax = propertyTrace.Tax,
            PropertyId = propertyTrace.Property.IdProperty,
        };
    }

    public static PropertyTrace ToEntity(PropertyTraceModel PropertyTraceModel)
    {
        return new PropertyTrace(
            PropertyTraceModel.IdPropertyTrace ?? string.Empty,
            PropertyTraceModel.DateSale,
            PropertyTraceModel.Name,
            PropertyTraceModel.Value,
            PropertyTraceModel.Tax
        );
    }

    public static PropertyTraceModel CreateToModel(CreatePropertyTrace propertyTrace)
    {
        return new PropertyTraceModel
        {
            DateSale = propertyTrace.DateSale,
            Name = propertyTrace.Name,
            Value = propertyTrace.Value,
            Tax = propertyTrace.Tax,
            PropertyId = propertyTrace.IdProperty,
        };
    }
}