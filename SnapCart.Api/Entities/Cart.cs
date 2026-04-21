namespace SnapCart.Api.Entities;

public class Cart
{
    public int Id { get; set; }
    public User User { get; set; } = new User();
    public int UserId { get; set; }
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
}
