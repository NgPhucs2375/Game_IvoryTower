using Godot;
using System;

namespace IvoryTower.Entities;

public partial class Player : CharacterBody2D
{
    // --- Các thông số xuất ra Inspector ---
    [ExportGroup("Movement Settings")]
    [Export] public float Speed = 300.0f;
    [Export] public float JumpVelocity = -450.0f;
    
    [ExportGroup("Shadow Dash Settings")]
    [Export] public float DashSpeed = 1000.0f;
    [Export] public float DashDuration = 0.15f;
    [Export] public float DashCooldown = 1.0f;
    [Export] public PackedScene GhostScene;

    [ExportGroup("References")]
    [Export] private Sprite2D _sprite;

    // --- Biến nội bộ ---
    private float _gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
    private bool _isDashing = false;
    private float _dashTimer = 0f;
    private float _dashCooldownTimer = 0f;
    private AnimationPlayer _animPlayer;

    public override void _Ready()
    {
        // Khởi tạo AnimationPlayer
        _animPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // 1. Xử lý thời gian hồi chiêu
        if (_dashCooldownTimer > 0)
            _dashCooldownTimer -= (float)delta;

        // 2. Xử lý Trọng lực
        if (!IsOnFloor() && !_isDashing)
            velocity.Y += _gravity * (float)delta;

        // 3. Kích hoạt Dash (Shift / K)
        if (Input.IsActionJustPressed("dash") && !_isDashing && _dashCooldownTimer <= 0)
        {
            _isDashing = true;
            _dashTimer = DashDuration;
            _dashCooldownTimer = DashCooldown;
            
            float moveDir = Input.GetAxis("move_left", "move_right");
            // Nếu đứng yên thì lướt theo hướng đang nhìn
            float dashDir = moveDir != 0 ? moveDir : (_sprite.FlipH ? -1 : 1);
            velocity.X = dashDir * DashSpeed;
            velocity.Y = 0;
        }

        // 4. Logic khi đang Dash
        if (_isDashing)
        {
            _dashTimer -= (float)delta;
            CreateGhost(); 
            
            if (_dashTimer <= 0) _isDashing = false;
        }
        else 
        {
            // 5. Di chuyển bình thường & Nhảy
            if (Input.IsActionJustPressed("jump") && IsOnFloor())
                velocity.Y = JumpVelocity;

            float direction = Input.GetAxis("move_left", "move_right");
            if (direction != 0)
                velocity.X = direction * Speed;
            else
                velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
        }

        // 6. Xoay mặt Sprite
        if (_sprite != null && velocity.X != 0)
        {
            _sprite.FlipH = velocity.X < 0;
        }

        Velocity = velocity;
        MoveAndSlide();

        // 7. NHÚNG TRỰC TIẾP: Hệ thống điều khiển Animation
        UpdateAnimations();
    }

private void UpdateAnimations()
{
    if (_animPlayer == null) return;

    string animToPlay = "";

    // Xác định tên animation cần chơi
    if (_isDashing) animToPlay = "dash";
    else if (!IsOnFloor()) animToPlay = Velocity.Y < 0 ? "jump" : "fall";
    else if (Mathf.Abs(Velocity.X) > 1) animToPlay = "run";
    else animToPlay = "idle";

    // KIỂM TRA: Nếu có animation đó thì mới Play, không thì thôi
    if (_animPlayer.HasAnimation(animToPlay))
    {
        _animPlayer.Play(animToPlay);
    }
    else
    {
        // In ra cảnh báo nhẹ nhàng thôi, không gây lỗi đỏ
        // GD.Print($"Lưu ý: Thiếu animation '{animToPlay}'"); 
    }
}
    private void CreateGhost()
    {
        if (GhostScene == null || _sprite == null) return;

        var ghost = GhostScene.Instantiate<Sprite2D>();
        GetParent().AddChild(ghost); 

        ghost.GlobalPosition = GlobalPosition;
        ghost.Texture = _sprite.Texture;
        ghost.FlipH = _sprite.FlipH;
        ghost.Scale = _sprite.Scale;
        
        // Màu tím đen đậm chất Shadow Slave
        ghost.Modulate = new Color(0.2f, 0.0f, 0.4f, 0.7f); 
    }
}