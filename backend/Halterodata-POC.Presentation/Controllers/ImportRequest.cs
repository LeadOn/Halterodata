// <copyright file="ImportRequest.cs" company="Grégoire Aubertin x Valentin Virot">
// Copyright (c) Grégoire Aubertin x Valentin Virot. All rights reserved.
// </copyright>

namespace Halterodata_POC.Presentation.Controllers;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Parameters of a Scoresheet import: <c>?season=9&amp;season=10&amp;after=12045</c>.
/// </summary>
public sealed class ImportRequest : IValidatableObject
{
    /// <summary>
    /// Most seasons accepted in one import.
    /// </summary>
    public const int MaxSeasons = 20;

    /// <summary>
    /// Gets or sets the Scoresheet season identifiers; repeat the parameter for several seasons.
    /// </summary>
    [FromQuery(Name = "season")]
    [Required]
    [MinLength(1)]
    [MaxLength(MaxSeasons)]
    public List<int> Seasons { get; set; } = [];

    /// <summary>
    /// Gets or sets the Scoresheet identifier after which results are read; 0 reads them all.
    /// </summary>
    [FromQuery(Name = "after")]
    [Range(0, int.MaxValue)]
    public int After { get; set; }

    /// <inheritdoc />
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (this.Seasons.Any(season => season < 1))
        {
            yield return new ValidationResult("Season identifiers are positive.", [nameof(this.Seasons)]);
        }
    }
}
