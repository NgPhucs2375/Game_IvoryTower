using Godot;
using System;
using IvoryTower.Entities; // Nhớ dùng đúng namespace của Player anh nhé

public partial class Spikes : Area2D
{
    public override void _Ready()
    {
        // "Nối dây" sự kiện: Khi có bất kỳ Body nào bước vào vùng này
        // Nó sẽ gọi đến hàm OnBodyEntered của chúng ta
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        // Kiểm tra xem cái vừa chạm vào gai có phải là Player không
        if (body is Player)
        {
            GD.Print("Sunny đã rơi trúng gai!");
            
            // Lệnh thần thánh để tải lại màn hình hiện tại
GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);        }
    }
}