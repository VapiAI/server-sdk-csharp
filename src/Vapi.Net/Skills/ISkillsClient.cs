namespace Vapi.Net;

public partial interface ISkillsClient
{
    /// <summary>
    /// Skills are in private beta, by invite only. See the [Skills guide](https://docs.vapi.ai/assistants/skills).
    /// </summary>
    WithRawResponseTask<SkillPaginatedResponse> SkillControllerFindAllAsync(
        SkillControllerFindAllRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Skills are in private beta, by invite only. See the [Skills guide](https://docs.vapi.ai/assistants/skills).
    /// </summary>
    WithRawResponseTask<Skill> SkillControllerCreateAsync(
        CreateSkillDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Skills are in private beta, by invite only. See the [Skills guide](https://docs.vapi.ai/assistants/skills).
    /// </summary>
    WithRawResponseTask<Skill> SkillControllerFindOneAsync(
        string id,
        SkillControllerFindOneRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Skills are in private beta, by invite only. See the [Skills guide](https://docs.vapi.ai/assistants/skills).
    /// </summary>
    WithRawResponseTask<Skill> SkillControllerRemoveAsync(
        string id,
        SkillControllerRemoveRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Saves the skill. With versioning on, a change publishes a new version and an identical save publishes none. On the first save of a skill created while versioning was off, its current content is published as `v1` before the change. Skills are in private beta, by invite only. See the [Skills guide](https://docs.vapi.ai/assistants/skills).
    /// </summary>
    WithRawResponseTask<Skill> SkillControllerUpdateAsync(
        string id,
        UpdateSkillDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the assistants that use this skill: the version each pins, or latest for assistants that follow it through model.skillIds. Skills are in private beta, by invite only. See the [Skills guide](https://docs.vapi.ai/assistants/skills).
    /// </summary>
    WithRawResponseTask<SkillUsageResponseDto> SkillControllerUsageAsync(
        string id,
        SkillControllerUsageRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Needs assistant versioning on for your organization; otherwise returns 400. Skills are in private beta, by invite only. See the [Skills guide](https://docs.vapi.ai/assistants/skills).
    /// </summary>
    WithRawResponseTask<SkillVersionPaginatedResponse> SkillControllerFindAllVersionsAsync(
        string id,
        SkillControllerFindAllVersionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Needs assistant versioning on for your organization; otherwise returns 400. Skills are in private beta, by invite only. See the [Skills guide](https://docs.vapi.ai/assistants/skills).
    /// </summary>
    WithRawResponseTask<SkillVersion> SkillControllerFindOneVersionAsync(
        string id,
        string version,
        SkillControllerFindOneVersionRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Needs assistant versioning on for your organization; otherwise returns 400. Skills are in private beta, by invite only. See the [Skills guide](https://docs.vapi.ai/assistants/skills).
    /// </summary>
    WithRawResponseTask<SkillVersion> SkillControllerVersionMetadataUpdateAsync(
        string id,
        string version,
        UpdateSkillVersionMetadataDto request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
