namespace ShoppingList3.Views;

public partial class ProductView : ContentView
{
    public event EventHandler? ProductDeleted;
    public event EventHandler? ProductChanged;

    public ProductView()
    {
        InitializeComponent();
        Loaded += (s, e) =>
        {
            var product = BindingContext as Models.Product;
            if (product != null && product.IsBought)
                NameLabel.TextDecorations = TextDecorations.Strikethrough;
        };
    }

    private void DecreaseQuantity(object sender, EventArgs e)
    {
        var product = BindingContext as Models.Product;
        if (product != null && product.Quantity > 0)
        {
            product.Quantity--;
            ProductChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void IncreaseQuantity(object sender, EventArgs e)
    {
        var product = BindingContext as Models.Product;
        if (product != null)
        {
            product.Quantity++;
            ProductChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void DeleteProduct(object sender, EventArgs e)
    {
        ProductDeleted?.Invoke(this, EventArgs.Empty);
    }

    private void OnQuantityEntryCompleted(object sender, EventArgs e)
    {
        ProductChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnBoughtChanged(object sender, CheckedChangedEventArgs e)
    {
        NameLabel.TextDecorations = e.Value ? TextDecorations.Strikethrough : TextDecorations.None;
        ProductChanged?.Invoke(this, EventArgs.Empty);
    }
}
