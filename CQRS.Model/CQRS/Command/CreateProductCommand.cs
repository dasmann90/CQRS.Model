namespace CQRS.Model.CQRS.Command
{
    public class CreateProductCommand
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
    }
}
