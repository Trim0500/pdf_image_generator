namespace pdf_image_generator.contracts.dtos;

public struct LoggerDTO
{
    public string RootCaller { get; set; }

    public string ClassName { get; set; }

    public string MethodName { get; set; }

    public string Message { get; set; }

    public object[] Args { get; set; }

    public override string ToString()
    {
        return $"[ {RootCaller} | {ClassName}.{MethodName} ]: {Message}";
    }
}
