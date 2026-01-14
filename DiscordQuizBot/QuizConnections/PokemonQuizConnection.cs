using Discord;
using DiscordQuizBot.Helpers;
using DiscordQuizBot.Models;
using DiscordQuizBot.Models.QuizModels;
using DiscordQuizBot.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Media;
using static DiscordQuizBot.Helpers.APIHelper;

namespace DiscordQuizBot.QuizConnections
{
    public class PokemonQuizConnection : IQuizConnection
    {
        public PokemonQuizConnection(IApiHelper api)
        {
            Api = api;
        }

        public IApiHelper Api { get; }

        public Question GetQuestion()
        {
            List<Fact> facts = new();
            Api.SetBaseHeader("https://pokeapi.co/api/v2/");
            int pokemonID = Random.Shared.Next(1, 1026); // between 0001 and 1025, same as pokedex ID on bulbapedia
            Pokemon pokemonInfo = GetPokemonInfo(pokemonID);
            PokemonSpecies speciesInfo = GetPokemonSpecies(pokemonID);
            List<LocationAreaEncounter> encounters = GetEncounters(pokemonID);

            
            if (pokemonInfo.abilities.Count > 0)
            {
                PokemonAbility ability = pokemonInfo.abilities[Random.Shared.Next(pokemonInfo.abilities.Count)];
                facts.Add(new Fact { FactText = $"**Possible Ability**: {ability.ability.name}", Gamestage = 1 });
            }

            if (pokemonInfo.held_items.Count > 0)
            {
                PokemonHeldItem item = pokemonInfo.held_items[Random.Shared.Next(pokemonInfo.held_items.Count)];
                facts.Add(new Fact { FactText = $"**Possible Held Item**: {item.item.name}", Gamestage = 1 });
            }

            if (pokemonInfo.moves.Count > 2)
            {
                List<PokemonMove> moves = pokemonInfo.moves.OrderBy(x => Random.Shared.Next())
                                                            .Take(3)
                                                            .ToList();
                facts.Add(new Fact { FactText = $"**3 Random Moves**: {moves[0].move.name}, {moves[1].move.name}, {moves[2].move.name}", Gamestage = 1 });
            }

            if (encounters.Count > 2)
            {
                List<LocationAreaEncounter> e = encounters.OrderBy(x => Random.Shared.Next())
                                                            .Take(3)
                                                            .ToList();
                facts.Add(new Fact { FactText = $"**3 Random Locations to encounter this Pokemon**:\n{e[0].location_area.name}\n{e[1].location_area.name}\n{e[2].location_area.name}", Gamestage = 1 });
            }

            if (speciesInfo.is_baby)
            {
                facts.Add(new Fact { FactText = $"**This Pokemon is a Baby**", Gamestage = 1 });
            }

            if (speciesInfo.is_legendary || speciesInfo.is_mythical)
            {
                facts.Add(new Fact { FactText = $"**This Pokemon is eiher legendary or mythical**", Gamestage = 1 });
            }

            if (speciesInfo.has_gender_differences)
            {
                facts.Add(new Fact { FactText = $"**This Pokemon has visual differences between male and female**", Gamestage = 1 });
            }

            if (speciesInfo.forms_switchable)
            {
                facts.Add(new Fact { FactText = $"**This Pokemon can switch between multiple forms**", Gamestage = 1 });
            }

            if (speciesInfo.habitat != null)
            {
                facts.Add(new Fact { FactText = $"**Habitat**: {speciesInfo.habitat.name}", Gamestage = 1 });
            }

            if (speciesInfo.pal_park_encounters.Count > 0)
            {
                string parkAreas = string.Join(", ", speciesInfo.pal_park_encounters.Select(t => t.area.name));
                facts.Add(new Fact { FactText = $"**Pal Park Areas Containing this Pokemon**: {parkAreas}", Gamestage = 1 });
            }

            Name frenchEntry = speciesInfo.names.FirstOrDefault(n => n.language.name == "fr");
            if (frenchEntry != null)
            {
                facts.Add(new Fact { FactText = $"**Name in French**: {frenchEntry.name}", Gamestage = 1 });
            }

            Genus genus = speciesInfo.genera.FirstOrDefault(x => x.language.name == "en");
            if (genus != null)
            {
                facts.Add(new Fact { FactText = $"**Known as**: The {genus.genus}", Gamestage = 2 });
            }

            if (speciesInfo.gender_rate == -1)
            {
                facts.Add(new Fact { FactText = $"**This Pokemon is Genderless**", Gamestage = 1 });
            }
            else
            {
                if (speciesInfo.gender_rate != 4)
                {
                    facts.Add(new Fact { FactText = $"**% Chance to be Female**: {(speciesInfo.gender_rate * 100) / 8}%", Gamestage = 1 });
                }
            }

            if (speciesInfo.evolves_from_species == null)
            {
                facts.Add(new Fact { FactText = $"**Has a previous evolution**: None", Gamestage = 1 });
            }
            else
            {
                facts.Add(new Fact { FactText = $"**Has a previous evolution**: Yes", Gamestage = 1 });
            }

            List<PokemonStat> stats = pokemonInfo.stats.OrderBy(x => Random.Shared.Next())
                                                            .Take(3)
                                                            .ToList();
            facts.Add(new Fact { FactText = $"**3 Stats**:\n{stats[0].stat.name}: {stats[0].base_stat}\n{stats[1].stat.name}: {stats[1].base_stat}\n{stats[2].stat.name}: {stats[2].base_stat}", Gamestage = 1 });

            string typeNames = string.Join(", ", pokemonInfo.types.Select(t => t.type.name));
            facts.Add(new Fact { FactText = $"**Types**: {typeNames}", Gamestage = 0 });

            string eggGroups = string.Join(", ", speciesInfo.egg_groups.Select(t => t.name));
            facts.Add(new Fact { FactText = $"**Egg Groups**: {eggGroups}", Gamestage = 1 });

            List<FlavorText> englishFlavourTexts = speciesInfo.flavor_text_entries.Where(f => f.language.name == "en").ToList();
            FlavorText flavourText = englishFlavourTexts[Random.Shared.Next(englishFlavourTexts.Count)];
            string f = flavourText.flavor_text.Replace("\n", " ").Replace("\f", " ");
            facts.Add(new Fact { FactText = $"**Random Flavor Text**: {MaskPokemonName(f, pokemonInfo.name)}", Gamestage = 2 });

            facts.Add(new Fact { FactText = $"**Height**: {pokemonInfo.height * 10}cm", Gamestage = 1 });
            facts.Add(new Fact { FactText = $"**Weight**: {pokemonInfo.weight * 0.1}kg", Gamestage = 1 });
            facts.Add(new Fact { FactText = $"**Capture Rate**: {speciesInfo.capture_rate}/of 255 (Higher means easier to catch)", Gamestage = 1 });
            facts.Add(new Fact { FactText = $"**Pokedex Sort Color**: {speciesInfo.color.name}", Gamestage = 1 });
            facts.Add(new Fact { FactText = $"**Shape**: {speciesInfo.shape.name}", Gamestage = 1 });
            facts.Add(new Fact { FactText = $"**Gen Introduced**: {speciesInfo.generation.name}", Gamestage = 0 });
            facts.Add(new Fact { FactText = $"**Name starts with**: {pokemonInfo.name[0]}", Gamestage = 1 });


            Question q = new Question
                {
                    DisplayAnswer = pokemonInfo.name,
                    Answer = [pokemonInfo.name.ToLower()],
                    AnswerImage = pokemonInfo.sprites.front_default,
                    Facts = facts,
                };
            return q;
        }

        public Pokemon GetPokemonInfo(int pokemonID)
        {
            using (HttpResponseMessage response = Api.GetData("pokemon/" + pokemonID + "/"))
            {
                if (response.IsSuccessStatusCode)
                {
                    Pokemon pokemonInfo = response.Content.ReadFromJsonAsync<Pokemon>().Result;
                    return pokemonInfo;
                }
                else
                {
                    throw new Exception(response.ReasonPhrase);
                }
            }
        }

        public PokemonSpecies GetPokemonSpecies(int pokemonID)
        {
            using (HttpResponseMessage response = Api.GetData("pokemon-species/" + pokemonID + "/"))
            {
                if (response.IsSuccessStatusCode)
                {
                    PokemonSpecies speciesInfo = response.Content.ReadFromJsonAsync<PokemonSpecies>().Result;
                    return speciesInfo;
                }
                else
                {
                    throw new Exception(response.ReasonPhrase);
                }
            }
        }

        public List<LocationAreaEncounter> GetEncounters(int pokemonID)
        {
            using (HttpResponseMessage response = Api.GetData("pokemon/" + pokemonID + "/encounters"))
            {
                if (response.IsSuccessStatusCode)
                {
                    List<LocationAreaEncounter> pokemonEncounters = response.Content.ReadFromJsonAsync<List<LocationAreaEncounter>>().Result;
                    return pokemonEncounters;
                }
                else
                {
                    throw new Exception(response.ReasonPhrase);
                }
            }
        }

        public string MaskPokemonName(string text, string name)
        {
            // Escapes special chars and looks for common plural endings
            string pattern = $@"\b{Regex.Escape(name)}(?:es|s)?\b";

            // If name ends in 'y', handle the 'ies' transformation
            if (name.EndsWith("y"))
            {
                string root = name.Substring(0, name.Length - 1);
                pattern = $@"\b({Regex.Escape(name)}|{Regex.Escape(root)}ies)\b";
            }

            return Regex.Replace(text, pattern, "XXX", RegexOptions.IgnoreCase);
        }
    }
}
