using System;
using System.Collections.Generic;

namespace BookStore.Data.Entities;

public partial class StudyMaterial
{
    public int Id { get; set; }

    public int UploaderId { get; set; }

    public string Title { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public string Category { get; set; } = null!;

    public decimal Price { get; set; }

    public bool IsFree { get; set; }

    public string FileUrl { get; set; } = null!;

    public string Description { get; set; } = null!;

    public double Rating { get; set; }

    public int DownloadsCount { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual User Uploader { get; set; } = null!;
}
