using System;
using System.Text.Json.Serialization;
using AmazonGuardduty.Core.Enum;

namespace AmazonGuardduty.Models.Enums;

/// <summary>
/// The type of the Amazon Web Services resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeResourceV2>))]
public sealed class ResourceTypeResourceV2 : OpenStringEnum<ResourceTypeResourceV2>
{
    private ResourceTypeResourceV2(string value) : base(value)
    {
    }

    public static readonly ResourceTypeResourceV2 Ec2Instance = new("EC2_INSTANCE");

    public static readonly ResourceTypeResourceV2 Ec2NetworkInterface = new("EC2_NETWORK_INTERFACE");

    public static readonly ResourceTypeResourceV2 S3Bucket = new("S3_BUCKET");

    public static readonly ResourceTypeResourceV2 S3Object = new("S3_OBJECT");

    public static readonly ResourceTypeResourceV2 AccessKey = new("ACCESS_KEY");

    public static readonly ResourceTypeResourceV2 EksCluster = new("EKS_CLUSTER");

    public static readonly ResourceTypeResourceV2 KubernetesWorkload = new("KUBERNETES_WORKLOAD");

    public static readonly ResourceTypeResourceV2 Container = new("CONTAINER");

    public static readonly ResourceTypeResourceV2 EcsCluster = new("ECS_CLUSTER");

    public static readonly ResourceTypeResourceV2 EcsTask = new("ECS_TASK");

    public static readonly ResourceTypeResourceV2 AutoscalingAutoScalingGroup = new("AUTOSCALING_AUTO_SCALING_GROUP");

    public static readonly ResourceTypeResourceV2 IamInstanceProfile = new("IAM_INSTANCE_PROFILE");

    public static readonly ResourceTypeResourceV2 CloudformationStack = new("CLOUDFORMATION_STACK");

    public static readonly ResourceTypeResourceV2 Ec2LaunchTemplate = new("EC2_LAUNCH_TEMPLATE");

    public static readonly ResourceTypeResourceV2 Ec2Vpc = new("EC2_VPC");

    public static readonly ResourceTypeResourceV2 Ec2Image = new("EC2_IMAGE");

    public static readonly ResourceTypeResourceV2 BedrockCustomModel = new("BEDROCK_CUSTOM_MODEL");

    public static readonly ResourceTypeResourceV2 BedrockImportedModel = new("BEDROCK_IMPORTED_MODEL");

    public static readonly ResourceTypeResourceV2 BedrockProvisionedModel = new("BEDROCK_PROVISIONED_MODEL");

    public static readonly ResourceTypeResourceV2 BedrockCustomModelDeployment = new("BEDROCK_CUSTOM_MODEL_DEPLOYMENT");

    public static readonly ResourceTypeResourceV2 BedrockInferenceProfile = new("BEDROCK_INFERENCE_PROFILE");

    public static readonly ResourceTypeResourceV2 BedrockApplicationInferenceProfile = new(
        "BEDROCK_APPLICATION_INFERENCE_PROFILE");

    public static readonly ResourceTypeResourceV2 BedrockPrompt = new("BEDROCK_PROMPT");

    public static readonly ResourceTypeResourceV2 BedrockPromptRouter = new("BEDROCK_PROMPT_ROUTER");

    public static readonly ResourceTypeResourceV2 BedrockGuardrail = new("BEDROCK_GUARDRAIL");

    public static readonly ResourceTypeResourceV2 SagemakerEndpoint = new("SAGEMAKER_ENDPOINT");

    public TResult Match<TResult>(Func<TResult> onEc2Instance,
        Func<TResult> onEc2NetworkInterface,
        Func<TResult> onS3Bucket,
        Func<TResult> onS3Object,
        Func<TResult> onAccessKey,
        Func<TResult> onEksCluster,
        Func<TResult> onKubernetesWorkload,
        Func<TResult> onContainer,
        Func<TResult> onEcsCluster,
        Func<TResult> onEcsTask,
        Func<TResult> onAutoscalingAutoScalingGroup,
        Func<TResult> onIamInstanceProfile,
        Func<TResult> onCloudformationStack,
        Func<TResult> onEc2LaunchTemplate,
        Func<TResult> onEc2Vpc,
        Func<TResult> onEc2Image,
        Func<TResult> onBedrockCustomModel,
        Func<TResult> onBedrockImportedModel,
        Func<TResult> onBedrockProvisionedModel,
        Func<TResult> onBedrockCustomModelDeployment,
        Func<TResult> onBedrockInferenceProfile,
        Func<TResult> onBedrockApplicationInferenceProfile,
        Func<TResult> onBedrockPrompt,
        Func<TResult> onBedrockPromptRouter,
        Func<TResult> onBedrockGuardrail,
        Func<TResult> onSagemakerEndpoint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2Instance => onEc2Instance(),
            _ when this == Ec2NetworkInterface => onEc2NetworkInterface(),
            _ when this == S3Bucket => onS3Bucket(),
            _ when this == S3Object => onS3Object(),
            _ when this == AccessKey => onAccessKey(),
            _ when this == EksCluster => onEksCluster(),
            _ when this == KubernetesWorkload => onKubernetesWorkload(),
            _ when this == Container => onContainer(),
            _ when this == EcsCluster => onEcsCluster(),
            _ when this == EcsTask => onEcsTask(),
            _ when this == AutoscalingAutoScalingGroup => onAutoscalingAutoScalingGroup(),
            _ when this == IamInstanceProfile => onIamInstanceProfile(),
            _ when this == CloudformationStack => onCloudformationStack(),
            _ when this == Ec2LaunchTemplate => onEc2LaunchTemplate(),
            _ when this == Ec2Vpc => onEc2Vpc(),
            _ when this == Ec2Image => onEc2Image(),
            _ when this == BedrockCustomModel => onBedrockCustomModel(),
            _ when this == BedrockImportedModel => onBedrockImportedModel(),
            _ when this == BedrockProvisionedModel => onBedrockProvisionedModel(),
            _ when this == BedrockCustomModelDeployment => onBedrockCustomModelDeployment(),
            _ when this == BedrockInferenceProfile => onBedrockInferenceProfile(),
            _ when this == BedrockApplicationInferenceProfile => onBedrockApplicationInferenceProfile(),
            _ when this == BedrockPrompt => onBedrockPrompt(),
            _ when this == BedrockPromptRouter => onBedrockPromptRouter(),
            _ when this == BedrockGuardrail => onBedrockGuardrail(),
            _ when this == SagemakerEndpoint => onSagemakerEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2Instance,
        Action onEc2NetworkInterface,
        Action onS3Bucket,
        Action onS3Object,
        Action onAccessKey,
        Action onEksCluster,
        Action onKubernetesWorkload,
        Action onContainer,
        Action onEcsCluster,
        Action onEcsTask,
        Action onAutoscalingAutoScalingGroup,
        Action onIamInstanceProfile,
        Action onCloudformationStack,
        Action onEc2LaunchTemplate,
        Action onEc2Vpc,
        Action onEc2Image,
        Action onBedrockCustomModel,
        Action onBedrockImportedModel,
        Action onBedrockProvisionedModel,
        Action onBedrockCustomModelDeployment,
        Action onBedrockInferenceProfile,
        Action onBedrockApplicationInferenceProfile,
        Action onBedrockPrompt,
        Action onBedrockPromptRouter,
        Action onBedrockGuardrail,
        Action onSagemakerEndpoint,
        Action<string> otherwise)
    {
        if (this == Ec2Instance) onEc2Instance();
        else if (this == Ec2NetworkInterface) onEc2NetworkInterface();
        else if (this == S3Bucket) onS3Bucket();
        else if (this == S3Object) onS3Object();
        else if (this == AccessKey) onAccessKey();
        else if (this == EksCluster) onEksCluster();
        else if (this == KubernetesWorkload) onKubernetesWorkload();
        else if (this == Container) onContainer();
        else if (this == EcsCluster) onEcsCluster();
        else if (this == EcsTask) onEcsTask();
        else if (this == AutoscalingAutoScalingGroup) onAutoscalingAutoScalingGroup();
        else if (this == IamInstanceProfile) onIamInstanceProfile();
        else if (this == CloudformationStack) onCloudformationStack();
        else if (this == Ec2LaunchTemplate) onEc2LaunchTemplate();
        else if (this == Ec2Vpc) onEc2Vpc();
        else if (this == Ec2Image) onEc2Image();
        else if (this == BedrockCustomModel) onBedrockCustomModel();
        else if (this == BedrockImportedModel) onBedrockImportedModel();
        else if (this == BedrockProvisionedModel) onBedrockProvisionedModel();
        else if (this == BedrockCustomModelDeployment) onBedrockCustomModelDeployment();
        else if (this == BedrockInferenceProfile) onBedrockInferenceProfile();
        else if (this == BedrockApplicationInferenceProfile) onBedrockApplicationInferenceProfile();
        else if (this == BedrockPrompt) onBedrockPrompt();
        else if (this == BedrockPromptRouter) onBedrockPromptRouter();
        else if (this == BedrockGuardrail) onBedrockGuardrail();
        else if (this == SagemakerEndpoint) onSagemakerEndpoint();
        else otherwise(Value);
    }
}
