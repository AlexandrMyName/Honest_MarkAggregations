using Avalonia.Controls;
using ReactiveUI;


namespace IKAMark.Utils.Aggregations.Models;


public class ProductsModel 
{

    /// <summary>
    /// Gtin товара 
    /// </summary> 
    public string Gtin { get; set; }
 
    /// <summary>
    /// Имя товара
    /// </summary> 
    public string Name { get; set; }
}