namespace Automation.Common
{
    public class Validator <M>
        where M : new()
    {
        protected M Map => new M();
    }
}
