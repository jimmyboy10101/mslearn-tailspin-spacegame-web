using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TailSpin.SpaceGame.Web.Models
{
    /// <summary>
    /// Represents a to-do item.
    /// </summary>
    public class TodoItem : Model
    {
        /// <summary>
        /// The title of the to-do item.
        /// </summary>
        [Required]
        [StringLength(200)]
        [JsonPropertyName("title")]
        public string Title { get; set; }

        /// <summary>
        /// The description of the to-do item.
        /// </summary>
        [StringLength(1000)]
        [JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// Whether the to-do item is completed.
        /// </summary>
        [JsonPropertyName("isCompleted")]
        public bool IsCompleted { get; set; }

        /// <summary>
        /// The date and time when the to-do item was created.
        /// </summary>
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// The date and time when the to-do item was completed.
        /// </summary>
        [JsonPropertyName("completedAt")]
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// The priority of the to-do item (1 = Low, 2 = Medium, 3 = High).
        /// </summary>
        [Range(1, 3)]
        [JsonPropertyName("priority")]
        public int Priority { get; set; } = 2; // Default to Medium
    }
}
