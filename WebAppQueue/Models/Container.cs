namespace WebAppQueue.Models;

public class Container
{
    public string CertificateId { get; set; } = string.Empty;
    public string ContainerName { get; set; } = string.Empty;

    public DateTime ValidTo { get; set; }
}
