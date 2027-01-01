/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Text.Json;
using FufuLauncher.Data.Entities;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace FufuLauncher.ViewModels;

public partial class GachaAnalysisViewModel
{
    #region Pool Metadata

    private const string CharacterPoolType = "301";
    private static readonly string[] CharacterPoolTypes = [CharacterPoolType, "400"];

    private Task FetchGachaPoolMetadataAsync(bool deferRefresh = false)
    {
        return Task.CompletedTask;
    }

    private List<GachaPoolMetadata> LoadPoolMetadataFromDb(params string[] poolTypes) =>
        _metadataRepo.GetPoolMetadataByType(poolTypes).Select(ToPoolMetadata).ToList();

    private List<GachaPoolMetadata> LoadCharacterPoolMetadata() => LoadPoolMetadataFromDb(CharacterPoolTypes);

    private List<CharacterPoolCandidate> LoadCharacterPoolCandidates() =>
        _metadataRepo.GetPoolMetadataByType(CharacterPoolTypes)
            .Select(entity => new CharacterPoolCandidate(ToPoolMetadata(entity), entity.PoolType))
            .ToList();

    private static GachaPoolMetadata ToPoolMetadata(GachaPoolMetadataEntity entity)
    {
        List<int> ids;
        try
        {
            ids = JsonSerializer.Deserialize<List<int>>(entity.UpItems) ?? new List<int>();
        }
        catch (JsonException)
        {
            ids = new List<int>();
        }

        List<string> names;
        try
        {
            names = JsonSerializer.Deserialize<List<string>>(entity.UpItemNames) ?? new List<string>();
        }
        catch (JsonException)
        {
            names = new List<string>();
        }

        var upItems = new List<GachaPoolItem>();
        for (var i = 0; i < ids.Count; i++)
        {
            upItems.Add(new GachaPoolItem
            {
                ItemId = ids[i],
                Name = i < names.Count ? names[i] : ""
            });
        }

        return new GachaPoolMetadata
        {
            Version = entity.Version,
            PoolName = entity.PoolName,
            BannerImageUrl = entity.BannerImageUrl,
            Start = entity.StartTime,
            End = entity.EndTime,
            Items = upItems
        };
    }

    private bool HasPoolMetadataCache()
    {
        return _metadataRepo.HasPoolMetadata();
    }

    private sealed record CharacterPoolCandidate(GachaPoolMetadata Pool, string PoolType);

    #endregion
}