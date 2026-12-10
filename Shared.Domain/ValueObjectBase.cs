namespace Shared.Domain
{
    public abstract class ValueObjectBase<T> : IValueObject<T> where T : class
    {
        public abstract bool SameValueAs(T valueObject);
        public abstract int HashCode();

        public override bool Equals(object obj)
        {
            return SameValueAs(obj as T);
        }

        public override int GetHashCode()
        {
            return HashCode();
        }

        public static bool operator ==(ValueObjectBase<T> left, ValueObjectBase<T> right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left.Equals(right);
        }

        public static bool operator !=(ValueObjectBase<T> left, ValueObjectBase<T> right)
        {
            return !(left == right);
        }
    }
}
