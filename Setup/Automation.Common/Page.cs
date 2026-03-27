namespace Automation.Common
{
    public class Page<M>
           where M : new()
    {
        protected M Map
        {
            get
            {
                return new M();
            }
        }
    }

    public class Page<M, V> : Page<M>
        where M : new()
        where V : Validator<M>, new()
    {
        private V validator => new V();

        public Page()
            : base()
        {
        }

        public V Validate()
        {
            return this.validator;
        }
    }
}
