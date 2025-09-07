
namespace EF_Demo_Assignment_1.Models
{
    internal class minLengthAttribute : Attribute
    {
        private int v;

        public minLengthAttribute(int v)
        {
            this.v = v;
        }
    }
}