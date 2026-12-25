using System;
using System.Collections.Generic;

namespace AionCfgManager
{
    /// <summary>Friendly group, description and source of the description for settings.</summary>
    public static class Info
    {
        public static readonly string[] Groups = { "All settings", "Changed", "Display", "Graphics", "Graphics (MRT)", "Sound", "Camera and game", "Other" };

        // Each description starts with a letter for its source; see SourceName.
        static readonly Dictionary<string, string> Text = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "g_auto_disconnect", "A|Disconnects you after long inactivity (1 = on)" },
            { "g_blade_fx", "A|Weapon trail style (0 = none, then standard or triangular)" },
            { "g_blade_time", "A|How long weapon trails last (default 0.1)" },
            { "g_blend_time", "A|Time to blend into the next animation (default 0.3)" },
            { "g_blendout_time", "A|Time to blend out of an animation (default 0.3)" },
            { "g_BlendSpine", "A|Which spine bone upper-body blending starts from" },
            { "g_cam_key_rot", "A|Camera turn speed with the keyboard (default 11)" },
            { "g_cam_rot_ratio", "A|Camera turn speed with the mouse (default 0.2)" },
            { "g_camMax", "A|Farthest camera distance (default 10)" },
            { "g_chainSkillChangeCooltimeDelay", "A|Delay before a chain skill's cooldown changes, in ms" },
            { "g_chainSkillIndicateDelay", "A|Delay before the chain skill prompt shows, in ms" },
            { "g_chatlog", "A|Saves chat to a log file. Damage meters need it (1 = on)" },
            { "g_client_var", "A|General-purpose test variable" },
            { "g_enableSkillVoice", "A|Character voices during skills (1 = on)" },
            { "g_IgnoreUICoolTime", "A|Ignores item and skill cooldowns in the interface (default 0)" },
            { "g_maxfps", "A|Highest frame rate (default 500)" },
            { "g_NoWarFog", "A|Fog of war switch" },
            { "g_open_aion_web", "A|Opens the Aion website when you quit (0 = no)" },
            { "g_save_preset", "A|Allows saving presets (1 = on)" },
            { "g_ThirdPersonRange", "A|Camera distance from your character, in metres (default 4)" },
            { "g_ui_scale", "A|Interface size (default 1)" },
            { "g_ui_stillview", "A|Draws the interface's 3D views as still images (1 = on)" },
            { "g_ui_tile", "A|Draws the interface from gathered tile images" },
            { "g_uiContour", "A|Draws outlines in the interface" },
            { "g_uiFX", "A|Interface effects (0 = off)" },
            { "g_verbose_animation", "A|Animation debug messages (0 = off)" },
            { "es_UpdateCamera", "A|Updates the camera. Leave at 1" },
            { "ac_animErrorClamp", "C|Keeps animations within their allowed error" },
            { "ac_clampTimeAnimation", "C|Time to correct an animation that has drifted" },
            { "ac_clampTimeEntity", "C|Time to correct a character that has drifted" },
            { "ca_AnimWarningLevel", "C|0 hides frequent animation warnings" },
            { "ca_disable_thread", "C|Temporary switch that turns the animation thread off" },
            { "ca_KeepModels", "C|1 keeps models in memory after their last use" },
            { "ca_lod_ratio", "C|How quickly characters drop to simpler models" },
            { "ca_thread", "C|Animation on its own thread (above 0 = on)" },
            { "ca_UseAnimationsCache", "C|Uses a cache of unpacked animations" },
            { "ca_UseDecals", "C|Marks on characters (0 = off)" },
            { "ca_UseFacialAnimation", "C|Facial animation (0 = off)" },
            { "ca_UsePhysics", "C|Character physics (0 = off)" },
            { "con_restricted", "C|Restricts console commands (0 = normal)" },
            { "e_AutoPrecacheCgf", "C|Loads models early (1 = all nearby, 2 = important ones)" },
            { "e_cbuffer", "C|Skips objects hidden behind others (0 = off, 1 = camera, 2 = also lights)" },
            { "e_Clouds", "C|Clouds (0 = off)" },
            { "e_CullVegActivation", "C|Vegetation activation distance limit (0 = no limit)" },
            { "e_DecalsAllowGameDecals", "C|Lets the game add marks such as impacts (0 = no)" },
            { "e_DecalsLifeTimeScale", "C|How long marks on surfaces last" },
            { "e_Dissolve", "C|Fades objects out with distance (0 = off)" },
            { "e_DynamicLights", "C|Moving light sources (0 = off)" },
            { "e_fog", "C|Fog (0 = off)" },
            { "e_GI", "C|Global illumination (0 = off)" },
            { "e_GsmCache", "C|Reuses sun shadows over several frames" },
            { "e_GsmLodsNum", "C|Number of sun shadow detail levels, 0 to 5" },
            { "e_LodCompMaxSize", "C|Lower switches more large objects to simpler models" },
            { "e_LodMin", "C|Lowest simplification step for objects. Higher = less detail" },
            { "e_LodMinTtris", "C|Ignores simpler models with fewer triangles than this" },
            { "e_LodRatio", "C|Distance at which objects switch to simpler models" },
            { "e_Lods", "C|Uses simpler models at a distance (1 = on)" },
            { "e_LodsForceUse", "C|Uses simpler models even when they save little" },
            { "e_MaxViewDistSpecLerp", "C|View distance blend (0 = low spec, 1 = very high spec)" },
            { "e_ObjQuality", "C|Object detail quality" },
            { "e_OcclusionCullingViewDistRatio", "C|Skips hidden-object tests for very distant objects" },
            { "e_ParticlesGI", "C|Global illumination on particles (0 = off)" },
            { "e_ParticlesMaxDrawScreen", "C|Largest size one particle may fill on screen" },
            { "e_ParticlesMaxScreenFill", "C|Largest screen area all particles together may fill" },
            { "e_ParticlesMinDrawPixels", "C|Skips particles smaller than this many pixels" },
            { "e_ParticlesObjectCollisions", "C|Particles bounce off objects (0 = off)" },
            { "e_ParticlesPreload", "C|Loads all particle effects at the start (1 = on)" },
            { "e_ParticlesQuality", "C|Particle detail quality" },
            { "e_ParticlesShadows", "C|Shadows on particles (0 = off)" },
            { "e_ParticlesThread", "C|Particles on their own thread (1 = on)" },
            { "e_PrecacheLevel", "C|Prepares objects right after a map loads (1 = on)" },
            { "e_PreloadMaterials", "C|Loads a map's materials early (1 = on)" },
            { "e_PrepareDeformableObjectsAtLoadTime", "C|Prepares objects while loading. Uses more memory" },
            { "e_Recursion", "C|Extra rendering for mirrors and similar (0 = off)" },
            { "e_Render", "C|Turns on world rendering. Leave at 1" },
            { "e_Shadows", "C|Shadows (0 = off)" },
            { "e_SkyBox", "C|Sky and moving clouds (0 = off)" },
            { "e_SkyQuality", "C|Dynamic sky quality (1 = very high, 2 = high)" },
            { "e_SkyType", "C|Sky type (0 = static, 1 = dynamic)" },
            { "e_StatObjBufferRenderTasks", "C|Where hidden-object tests run" },
            { "e_StatObjPreload", "C|Loads a map's models efficiently (1 = on)" },
            { "e_StreamCgf", "C|Loads models while you play (0 = off)" },
            { "e_Sun", "C|Sunlight (0 = off)" },
            { "e_TerrainAo", "C|Soft shading on terrain (0 = off)" },
            { "e_TerrainLodRatio", "C|Terrain shape detail" },
            { "e_TerrainOcclusionCullingMaxDist", "C|Distance for skipping things hidden behind hills" },
            { "e_TerrainTextureLodRatio", "C|Terrain texture detail with distance" },
            { "e_VegetationSprites", "C|Draws far plants as flat images (1 = on)" },
            { "e_VegetationSpritesDistanceCustomRatioMin", "C|Limit for the flat-plant distance" },
            { "e_VegetationUseTerrainColor", "C|Blends plants with the ground color" },
            { "e_ViewDistRatio", "C|View distance for objects" },
            { "e_ViewDistRatioCustom", "C|View distance for players, AI and vehicles" },
            { "e_ViewDistRatioDetail", "C|View distance for small details" },
            { "e_ViewDistRatioLights", "C|View distance for lights" },
            { "e_ViewDistRatioVegetation", "C|View distance for plants" },
            { "es_DebrisLifetimeScale", "C|How long debris stays" },
            { "i_iceeffects", "C|Weapon effects in icy areas (0 = off)" },
            { "i_mouse_accel", "C|Mouse acceleration (0 = off)" },
            { "i_mouse_inertia", "C|Mouse inertia (0 = off)" },
            { "i_mouse_smooth", "C|Mouse smoothing (1 = very smooth, 30 = almost none)" },
            { "i_particleeffects", "C|Particles from item effects (0 = off)" },
            { "i_precache", "C|Loads items while the map loads (1 = on)" },
            { "i_rejecteffects", "C|Ejected ammo effects (0 = off)" },
            { "q_ShaderGeneral", "C|General shader quality (0 = low to 3 = very high)" },
            { "q_ShaderPostProcess", "C|Post-processing shader quality (0 = low to 3 = very high)" },
            { "q_ShaderTerrain", "C|Terrain shader quality (0 = low to 3 = very high)" },
            { "q_ShaderVegetation", "C|Plant shader quality (0 = low to 3 = very high)" },
            { "r_AntialiasingMode", "C|Anti-aliasing type (0 = none)" },
            { "r_AntialiasingTAASharpening", "C|Sharpening for one anti-aliasing type" },
            { "r_Batching", "C|Groups drawing work together (1 = on)" },
            { "r_MaterialsBatching", "C|Groups objects that share a material (1 = on)" },
            { "r_Beams", "C|Light beams (0 = off)" },
            { "r_Brightness", "C|Brightness (default 0.5)" },
            { "r_ChromaticAberration", "C|Color fringing at screen edges (0 = off)" },
            { "r_ColorGrading", "C|Color grading (0 = off)" },
            { "r_DeferredShadingAmbientLights", "C|Ambient light processing (0 = off)" },
            { "r_DepthOfField", "C|Depth of field blur (0 = off)" },
            { "r_DrawNearFOV", "C|Field of view for objects very close to the camera (default 60)" },
            { "r_DrawNearZRange", "C|Depth range for objects very close to the camera (default 0.1)" },
            { "r_FlaresTessellationRatio", "C|Lens flare mesh detail, 0 to 1" },
            { "r_FogShadows", "C|Shadows in fog (0 = off)" },
            { "r_FogShadowsWater", "C|Fog shadows in water (0 = off)" },
            { "r_FSAA_quality", "C|Anti-aliasing quality level" },
            { "r_FullscreenPreemption", "C|Stops pop-ups from pushing the game out of fullscreen (1 = on)" },
            { "r_GeomInstancing", "C|Draws repeated objects in one go (default 1 = on)" },
            { "r_HDRBrightLevel", "C|HDR bloom strength" },
            { "r_HDRGrainAmount", "C|Film grain" },
            { "r_MSAA", "C|Hardware anti-aliasing (0 = off)" },
            { "r_MultiGPU", "C|SLI or Crossfire support (0 = off, 1 = on, 2 = automatic)" },
            { "r_MultiThreaded", "C|Rendering on its own thread (0 = off, 1 = on, 2 = automatic)" },
            { "r_NoDrawNear", "C|1 hides objects very close to the camera" },
            { "r_ParticlesHalfRes", "C|Particles at half resolution (0 = off, 1 = on, 2 = forced)" },
            { "r_ParticlesHalfResBlendMode", "C|Which particles use half resolution (0 = alpha, 1 = additive)" },
            { "r_ParticlesTessellation", "C|Particle tessellation, DirectX 11 only" },
            { "r_PostProcessEffects", "C|Post-processing effects (0 = off)" },
            { "r_PostProcessFilters", "C|Post-processing filters (0 = off)" },
            { "r_PostProcessGameFx", "C|Post-processing for game effects (0 = off)" },
            { "r_Rain", "C|Rain (0 = off, 1 = on, 2 = blocked by roofs)" },
            { "r_ssao", "C|Soft contact shading (0 = off)" },
            { "r_ssdo", "C|Directional contact shading (0 = off)" },
            { "r_SSReflections", "C|Screen-space reflections (0 = off)" },
            { "r_StencilBits", "C|Stencil precision (default 8)" },
            { "r_SunShafts", "C|Sun shafts (0 = off)" },
            { "r_TexMaxAnisotropy", "C|Highest anisotropic filtering level" },
            { "r_TexturesStreamingSkipMips", "C|Sharpest texture levels to skip. Higher = blurrier" },
            { "r_TexturesStreamPoolSize", "C|Memory for streamed textures, in MB" },
            { "r_UseParticlesRefraction", "C|Particles that bend light (0 = off)" },
            { "r_UseSoftParticles", "C|Soft particle edges (0 = off)" },
            { "r_VSync", "C|Vertical sync (0 = off)" },
            { "r_WaterCaustics", "C|Light patterns under water (0 = off)" },
            { "r_WaterGodRays", "C|Light rays under water (0 = off)" },
            { "s_FormatSampleRate", "C|Sound output sample rate (default 48000)" },
            { "s_MusicVolume", "C|Music volume, 0 to 1" },
            { "sys_DeactivateConsole", "C|Hides the console (0 = normal, 1 = hidden)" },
            { "sys_job_system_enable", "C|Spreads work over CPU threads (0 = off)" },
            { "sys_main_CPU", "C|CPU core for the main thread (0 = first core)" },
            { "sys_physics_CPU", "C|CPU core for physics (0 = first core)" },
            { "sys_preload", "C|Loads game resources early (1 = on)" },
            { "sys_spec_GameEffects", "C|Quality group: game effects" },
            { "sys_spec_light", "C|Quality group: lights" },
            { "sys_spec_ObjectDetail", "C|Quality group: view distance, model detail, plants" },
            { "sys_spec_Particles", "C|Quality group: particles" },
            { "sys_spec_Physics", "C|Quality group: physics" },
            { "sys_spec_PostProcessing", "C|Quality group: motion blur, depth of field, sun shafts" },
            { "sys_spec_Quality", "C|Quality group: renderer and shaders" },
            { "sys_spec_Shading", "C|Quality group: lighting" },
            { "sys_spec_Shadows", "C|Quality group: shadows" },
            { "sys_spec_Sound", "C|Quality group: sound" },
            { "sys_spec_Texture", "C|Quality group: texture filtering" },
            { "sys_spec_TextureResolution", "C|Quality group: texture memory and sharpness" },
            { "sys_spec_VolumetricEffects", "C|Quality group: clouds and light beams" },
            { "sys_SSInfo", "C|Developer file information for errors (0 = off)" },
            { "sys_warnings", "C|Prints engine warnings (0 = off)" },
            { "sys_WER", "C|Windows Error Reporting (0 = off)" },
            { "ca_ambient_light_range", "F|How far the light around your character reaches" },
            { "ca_EnableDecals", "F|Marks on characters (0 = off)" },
            { "d3d9_TextureFilter", "F|Texture filtering, BILINEAR or TRILINEAR (sharper)" },
            { "e_beach", "F|Shoreline waves (0 = off)" },
            { "e_cgf_load_lods", "F|Loads simpler models for distant objects (1 = on)" },
            { "e_decals", "F|Marks on surfaces (0 = off)" },
            { "e_flocks", "F|Birds and fish (0 = off)" },
            { "e_light_maps_quality", "F|Light map quality (0 = low, may glitch, to 2 = high)" },
            { "e_max_entity_lights", "F|Most lights that can affect one object" },
            { "e_particles_lod", "F|Particle detail (0.5 = low, 1 = full)" },
            { "e_particles_max_count", "F|Most particles on screen (0 = no particle effects)" },
            { "e_shadow_maps", "F|Shadows (0 = off, except some fixed ones)" },
            { "e_stencil_shadows", "F|Sharp stencil shadows (0 = off)" },
            { "e_vegetation_min_size", "F|Skips plants smaller than this" },
            { "e_vegetation_sprites_distance_ratio", "F|Distance at which plants become flat images" },
            { "p_lightrange", "F|Range of the player's light" },
            { "r_checkSunVis", "F|How the engine checks if the sun is visible, 0 to 3" },
            { "r_ColorBits", "F|Color depth. Below 32 may glitch" },
            { "r_DetailDistance", "F|Distance for close-up surface detail" },
            { "r_DetailNumLayers", "F|Close-up detail layers per surface, 0 to 2" },
            { "r_DetailTextures", "F|Close-up surface detail (0 = off)" },
            { "r_Driver", "F|Graphics driver to use, such as Direct3D9" },
            { "r_EnhanceImage", "F|Image enhancement (0 = off)" },
            { "r_EnvCMResolution", "F|Reflection cube map size (0 = 64 px, 1 = 128, 2 = 256)" },
            { "r_EnvCMupdateInterval", "F|Time between reflection updates. Higher = more FPS" },
            { "r_EnvLightCMSize", "F|Lighting cube map size in pixels, 4 to 64" },
            { "r_EnvTexResolution", "F|Environment texture size (0 = 64 px, 1 = 128, 2 = 256, 3 = 512)" },
            { "r_EnvTexUpdateInterval", "F|Time between environment updates. Higher = more FPS" },
            { "r_Flares", "F|Lens flares (0 = off)" },
            { "r_FSAA_samples", "F|Anti-aliasing samples. More = smoother and slower" },
            { "r_Height", "F|Screen height in pixels" },
            { "r_Width", "F|Screen width in pixels" },
            { "r_MotionBlur", "F|Motion blur (0 = off)" },
            { "r_Quality_BumpMapping", "F|Bump mapping (0 = none to 3 = very high)" },
            { "r_SelfShadow", "F|Characters cast shadows on themselves (0 = off)" },
            { "r_ShadowBlur", "F|Shadow edge blur (0 = off and fastest, 1 to 3 = blur types)" },
            { "r_TexResolution", "F|Texture sharpness (0 = full, 1 = half, 2 = quarter)" },
            { "r_TexBumpResolution", "F|Bump texture sharpness (0 = full, 1 = half, 2 = quarter)" },
            { "r_TexSkyResolution", "F|Sky texture sharpness (0 = full, 1 = half, 2 = quarter)" },
            { "r_Texture_Anisotropic_Level", "F|Anisotropic filtering, 1 to 16. Higher = sharper at angles" },
            { "r_Vegetation_PerpixelLight", "F|Better lighting on plants (0 = off)" },
            { "r_VolumetricFog", "F|Volumetric fog (0 = off)" },
            { "r_WaterReflections", "F|Objects reflect in water (0 = off)" },
            { "r_WaterRefractions", "F|Water bends light (0 = off)" },
            { "s_SampleRate", "F|Sound sample rate" },
            { "sys_skiponlowspec", "F|Skips optional objects such as birds and fish (1 = on)" },
            { "ca_EnableCubicBlending", "P|Smoother animation blending. Effect unconfirmed" },
            { "d3d9_TripleBuffering", "P|Triple buffering (1 = on)" },
            { "e_ent_view_dist_ratio", "P|View distance for trees, torches and smoke" },
            { "e_light_maps", "P|Light maps (1 = on)" },
            { "e_obj_min_view_dist", "P|Least view distance for objects and player models" },
            { "e_obj_view_dist_ratio", "P|View distance for objects" },
            { "e_objects_fade_on_distance", "P|Objects fade out with distance (0 = no)" },
            { "e_vegetation_bending", "P|How much plants sway in the wind" },
            { "e_water_ocean_soft_particles", "P|Soft particles on ocean water (0 = off)" },
            { "g_minFOV", "P|Field of view, 1 to 180. The in-game menu resets it to 60" },
            { "r_FSAA", "P|Anti-aliasing (0 = off)" },
            { "r_rendermode", "P|Color style (0 = default, 3 = cold, 4 = cartoon, 5 = cinema)" },
            { "r_ShadowJittering", "P|Softens shadow edges (0 = off)" },
            { "r_SpecAntialias", "P|Smooths shiny edges (0 = off)" },
            { "r_PseudoFullscreen", "N|Borderless fullscreen window (1 = on)" },
            { "g_cfg_video_screen_res", "N|Screen resolution option" },
            { "s_MasterVolume", "N|Master volume, 0 to 1" },
            { "s_MusicMute", "N|Mutes music (1 = muted)" },
            { "s_SFXMute_COMMENT_SYSTEM", "N|Mutes system voices (1 = muted)" },
            { "s_SFXVolume_COMMENT_GOSSIP", "N|Voice volume: gossip, 0 to 1" },
            { "s_SFXVolume_COMMENT_NPC", "N|Voice volume: NPCs, 0 to 1" },
            { "s_SFXVolume_COMMENT_QUEST", "N|Voice volume: quests, 0 to 1" },
            { "s_SFXVolume_COMMENT_SYSTEM", "N|Voice volume: system, 0 to 1" },
            { "s_SFXVolume_ENV", "N|Environment sound volume, 0 to 1" },
            { "s_SFXVolume_FX", "N|Effect sound volume, 0 to 1" },
            { "s_SFXVolume_UI", "N|Interface sound volume, 0 to 1" },
            { "s_SFXVolume_WEATHER", "N|Weather sound volume, 0 to 1" },
            { "g_cfg_version", "N|Settings version. Best left alone" },
            { "g_aionHeapSize", "N|Memory setting. Best left alone" },
            { "g_showFps", "N|Shows FPS (1 = on)" },
            { "g_show_breath", "N|Visible breath" },
            { "e_maxdistance_terrain", "N|Terrain view distance" },
            { "e_maxdistance_entities", "N|View distance for objects and characters" },
            { "e_maxdistance_ratio_entities", "N|View distance ratio for objects and characters" },
            { "e_particles_fullfx", "N|Full particle effects" },
            { "e_water_render_distance", "N|Water view distance" },
            { "e_waterocean", "N|Ocean water (0 = off)" },
            { "e_weather_fx_enable", "N|Weather effects (0 = off)" },
            { "e_proc_vegetation", "N|Automatically placed plants (0 = off)" },
            { "e_vegetation", "N|Plants (0 = off)" },
            { "e_vegetation_wind", "N|Plants move in the wind (0 = off)" },
            { "r_BatchType", "N|How drawing work is grouped" },
            { "r_fx_draw", "N|Effect drawing" },
            { "r_ShaderModel", "N|Shader model" },
            { "r_TexLMResolution", "N|Light map sharpness, probably like r_TexResolution" },
            { "r_WaterReflections_MaxViewDist", "N|Water reflection distance" },
            { "r_FullScreenWidth", "N|Fullscreen width in pixels" },
            { "r_FullScreenHeight", "N|Fullscreen height in pixels" },
            { "net_blaze_voip_enable", "N|Voice chat (0 = off)" },
            { "net_blaze_voip_enable_ptt", "N|Push to talk for voice chat (0 = off)" },
            { "net_blaze_voip_playback_volume", "N|Voice chat volume" },
            { "sys_AdaptiveCharLOD", "N|Changes character detail automatically" },
            { "sys_FixedFrame", "N|Fixed frame rate (0 = off)" },
            { "sys_fixedframe_target", "N|Target for the fixed frame rate" },
            { "sys_maxFPS", "N|Highest frame rate (-1 = probably no limit)" },
            { "g_muteMyPet", "N|Mutes your pet (1 = on)" },
            { "g_radialBlur", "N|Radial blur (0 = off)" },
        };

        // SystemOptionGraphics.cfg names. The same names with MG_ belong to the second graphics profile.
        static readonly Dictionary<string, string> Menu = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "BACKGROUND", "Background" }, { "EFFECT", "Effects" }, { "ENTITY_DISTANCE", "Object view distance" },
            { "GENERAL", "Overall preset" }, { "BLOOM", "Bloom" }, { "GLOW", "Glow" }, { "BUMP", "Bump mapping" },
            { "DISTANCE_FOCUS", "Depth of field" }, { "FSAA", "Anti-aliasing" }, { "USE_FSAA", "Use anti-aliasing (1 = on)" },
            { "SHADER", "Shader" }, { "SHADOW", "Shadow" }, { "SKILL_FX", "Skill effects" }, { "SUN", "Sun shafts" },
            { "TERRAIN_DISTANCE", "Terrain view distance" }, { "TEXTURE", "Texture" }, { "WATER", "Water" },
            { "WEATHER_LAYER", "Weather layer" }, { "WEATHER_FX", "Weather effects" }, { "FULLSCREEN", "Fullscreen (1 = on)" },
            { "FULLSCREEN_WIDTH", "Screen width in pixels" }, { "FULLSCREEN_HEIGHT", "Screen height in pixels" },
            { "WINDOWFULLSCREEN", "Borderless fullscreen window (1 = on)" }, { "VERTICAL_SYNC", "Vertical sync (1 = on)" },
            { "FIXED_FRAME", "Frame cap" }, { "USE_MG", "Use the second graphics profile (1 = on)" },
            { "VERSION", "Settings version. Best left alone" },
        };

        static readonly Dictionary<string, string> Option = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "BACKGROUND", "background" }, { "BUMP", "bump mapping" }, { "CAMERA", "camera" }, { "DOF", "depth of field" },
            { "EFFECT", "effects" }, { "ENTITY_DIST", "object view distance" }, { "ENV_TEX", "environment texture" },
            { "FSAA", "anti-aliasing" }, { "GENERAL", "overall preset" }, { "GLARE", "glare" }, { "GLOW", "glow" },
            { "LOWEST", "lowest" }, { "MODEL_CACHE", "model cache" }, { "SHADER", "shader" }, { "SHADOW", "shadow" },
            { "SKILLFX", "skill effects" }, { "SUNSHAFT", "sun shafts" }, { "TERRAIN_DIST", "terrain view distance" },
            { "TEXTURE", "texture" }, { "WATER", "water" }, { "WEATHERLAYER", "weather layer" },
        };

        const string Video = "g_cfg_video_", Mrt = "g_cfg_video_MRT_";

        static bool Is(string s, string prefix) { return s.StartsWith(prefix, StringComparison.OrdinalIgnoreCase); }

        public const string SourceHelp = "Aion: the help text in Aion's own console. CryEngine: Crytek's documentation, usually for a later engine version. "
            + "Far Cry: a tweak guide for the first CryEngine game. Players: Aion players' guides. Guess: worked out from the setting's name. Unknown: nothing found.";

        static string SourceName(char c)
        {
            return c == 'A' ? "Aion" : c == 'C' ? "CryEngine" : c == 'F' ? "Far Cry" : c == 'P' ? "Players" : "Guess";
        }

        static readonly Dictionary<string, string> ByPlainName = PlainNames();

        // Later engine versions renamed e_view_dist_ratio to e_ViewDistRatio and so on.
        static string Plain(string name) { return name.Replace("_", "").ToLowerInvariant(); }

        static Dictionary<string, string> PlainNames()
        {
            Dictionary<string, string> d = new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> t in Text) d[Plain(t.Key)] = t.Value;
            return d;
        }

        /// <summary>Returns the description, and where it comes from. An unknown setting has no description.</summary>
        public static string Describe(string name, out string source)
        {
            string d;
            if (Text.TryGetValue(name, out d) || ByPlainName.TryGetValue(Plain(name), out d))
            {
                source = SourceName(d[0]);
                return d.Substring(2);
            }
            source = "Guess";
            if (Is(name, Mrt) && Option.TryGetValue(name.Substring(Mrt.Length), out d)) return "In-game option (MRT mode): " + d;
            if (Is(name, Video) && Option.TryGetValue(name.Substring(Video.Length), out d)) return "In-game option: " + d;
            if (Menu.TryGetValue(name, out d)) return d;
            if (Is(name, "MG_") && Menu.TryGetValue(name.Substring(3), out d)) return d + " (second graphics profile)";
            source = "Unknown";
            return "";
        }

        public static string GroupOf(string name)
        {
            string n = name.ToLowerInvariant();
            if (Is(n, "mg_")) return "Graphics (MRT)";
            if (n.Contains("fullscreen") && !Is(n, "r_")) return "Display";
            if (Menu.ContainsKey(name)) return "Graphics";
            if (n == "r_width" || n == "r_height" || n == "r_pseudofullscreen" || n == "g_cfg_video_screen_res") return "Display";
            if (Is(n, Mrt)) return "Graphics (MRT)";
            if (Is(n, Video) || Is(n, "r_") || Is(n, "e_") || n == "g_fxlevel") return "Graphics";
            if (Is(n, "s_")) return "Sound";
            if (Is(n, "g_")) return "Camera and game";
            return "Other";
        }
    }
}
