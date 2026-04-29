using System;

public interface IClickableUIElement
{
    void OnClick();
}

public interface IHoverableUIElement
{
    void OnHover();
}

public interface IDraggableUIElement
{
    void OnDrag();
}

public class InventoryButton : IClickableUIElement, IHoverableUIElement
{
    public void OnClick()
    {
        Console.WriteLine("Inventory button clicked");
    }

    public void OnHover()
    {
        Console.WriteLine("Inventory button hover");
    }
}

public class InventoryItemSlot : IHoverableUIElement, IDraggableUIElement
{
    public void OnHover()
    {
        Console.WriteLine("Item slot hover");
    }

    public void OnDrag()
    {
        Console.WriteLine("Dragging item slot");
    }
}