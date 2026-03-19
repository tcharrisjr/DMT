namespace DMT.Web.Domain.Common.Abstractions;

public interface ITimeStamped
{
    DateTime CreatedOn { get; set; }
    DateTime ModifiedOn { get; set; }
}
