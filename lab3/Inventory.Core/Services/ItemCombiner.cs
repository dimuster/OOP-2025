using Inventory.Core.Items;

namespace Inventory.Core.Services;

public interface IItemCombiner
{
    bool TryCombine(IItem left, IItem right, out IItem? combinedItem);
}

public sealed class DefaultItemCombiner : IItemCombiner
{
    public bool TryCombine(IItem left, IItem right, out IItem? combinedItem)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left is ICombinable leftCombinable && leftCombinable.CanCombineWith(right))
        {
            combinedItem = leftCombinable.CombineWith(right);
            return true;
        }

        if (right is ICombinable rightCombinable && rightCombinable.CanCombineWith(left))
        {
            combinedItem = rightCombinable.CombineWith(left);
            return true;
        }

        combinedItem = null;
        return false;
    }
}
