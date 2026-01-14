namespace ShoppingList3.Views;
using ShoppingList3.Models;
using ShoppingList3.Views;
using System.Text.Json;

public partial class ShoppingListPage : ContentPage
{

	List<Product> products = new();
	string path = Path.Combine(FileSystem.AppDataDirectory, "products.json");
    public ShoppingListPage()
    {
        InitializeComponent();
        LoadProductsFile();
        RefreshView();
    }

    private void AddProduct(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
            return;

        products.Add(new Product
        {
            Name = NameEntry.Text,
            Unit = UnitEntry.Text,
            Quantity = int.TryParse(QuantityEntry.Text, out var qty) ? qty : 1,
            IsBought = false
        });

        NameEntry.Text = string.Empty;
        QuantityEntry.Text = string.Empty;
        UnitEntry.Text = string.Empty;

        SaveProductsFile();
        RefreshView();
    }

    private void RefreshView()
    {
        ProductsLayout.Children.Clear();

        foreach (var product in products.Where(p => !p.IsBought))
            AddProductView(product);

        foreach (var product in products.Where(p => p.IsBought))
            AddProductView(product);
    }

    private void AddProductView(Product product)
    {
        var view = new ProductView();
        view.BindingContext = product;

        view.ProductDeleted += (s, e) =>
        {
            products.Remove(product);
            SaveProductsFile();
            RefreshView();
        };

        view.ProductChanged += (s, e) =>
        {
            SaveProductsFile();
            RefreshView();
        };

        ProductsLayout.Children.Add(view);
    }

    private void SaveProductsFile()
    {
        var json = JsonSerializer.Serialize(products);
        File.WriteAllText(path, json);
    }

    private void LoadProductsFile()
    {
        if (!File.Exists(path)) return;

        var json = File.ReadAllText(path);
        products = JsonSerializer.Deserialize<List<Product>>(json) ?? new();
    }
}