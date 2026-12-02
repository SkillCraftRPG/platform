using Krakenar.Contracts;

namespace SkillCraft.Cms.Core.Spells.Models;

public class SpellModel : Aggregate
{
  public string Slug { get; set; } = string.Empty;
  public string Name { get; set; } = string.Empty;

  public int Tier { get; set; }

  public string? MetaDescription { get; set; }
  public string? Summary { get; set; }
  public string? HtmlContent { get; set; }

  public List<AstrologicalSign> AstrologicalSigns { get; set; } = [];

  public List<SpellAbilityModel> Abilities { get; set; } = [];
  public List<SpellCategoryModel> Categories { get; set; } = [];

  public override string ToString() => $"{Name} | {base.ToString()}";
}
