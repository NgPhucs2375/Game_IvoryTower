using Godot;

public partial class Ghost : Sprite2D
{
    public override void _Ready()
    {
        // Hiệu ứng mờ dần trong 0.4 giây rồi tự xóa mình
        Tween tween = CreateTween();
        tween.TweenProperty(this, "modulate:a", 0.0f, 0.4f);
        tween.Finished += () => QueueFree(); 
    }
}