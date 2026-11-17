
using UnityEngine;
using System.Collections.Generic;

public class StormlightEffect : MonoBehaviour
{
    [Header("References")]
    public Transform absorptionPoint;

    [Tooltip("Particle System prefab used for each lantern.")]
    public ParticleSystem particlePrefab;

    [Header("Movement")]
    public float particleSpeed = 2f;
    public float maxSpeed = 7f;
    public float acceleration = 4f;
    public float turbulence = 0.25f;

    private bool isAbsorbing;

    private class LanternEmitter
    {
        public Light lantern;
        public ParticleSystem particles;
        public ParticleSystem.Particle[] buffer;
        public int lastUpdatedFrame;
    }

    private Dictionary<Light, LanternEmitter> emitters =
        new Dictionary<Light, LanternEmitter>();

    public void StartAbsorbing()
    {
        isAbsorbing = true;
    }

    public void StopAbsorbing()
    {
        isAbsorbing = false;

        foreach (var emitter in emitters.Values)
        {
            StopEmitter(emitter);
        }
    }

    // Called whenever a lantern is detected by Surgebinding.
    public void UpdateLantern(Light lantern, bool shouldEmit)
    {
        if (lantern == null)
        {
            return;
        }

        LanternEmitter emitter = GetEmitter(lantern);

        emitter.lastUpdatedFrame = Time.frameCount;

        if (isAbsorbing && shouldEmit)
        {
            StartEmitter(emitter);
        }
        else
        {
            StopEmitter(emitter);
        }
    }

    private LanternEmitter GetEmitter(Light lantern)
    {
        if (emitters.TryGetValue(lantern, out LanternEmitter existing))
        {
            return existing;
        }

        ParticleSystem newParticles = Instantiate(particlePrefab, lantern.transform.position, Quaternion.identity);

        newParticles.name = "Stormlight Stream - " + lantern.name;

        var main = newParticles.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startSpeed = 0f;
        main.playOnAwake = false;

        LanternEmitter emitter = new LanternEmitter
        {
            lantern = lantern,
            particles = newParticles,
            buffer = new ParticleSystem.Particle[2000],
            lastUpdatedFrame = Time.frameCount
        };

        emitters.Add(lantern, emitter);

        return emitter;
    }

    private void StartEmitter(LanternEmitter emitter)
    {
        if (!emitter.particles.isPlaying)
        {
            emitter.particles.Play();
        }
    }

    private void StopEmitter(LanternEmitter emitter)
    {
        if (emitter.particles.isEmitting)
        {
            emitter.particles.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    private void LateUpdate()
    {
        foreach (var emitter in emitters.Values)
        {
            // Stop emitting if the lantern wasn't detected this frame.
            if (!isAbsorbing || emitter.lastUpdatedFrame != Time.frameCount || emitter.lantern == null || emitter.lantern.intensity <= 0f)
            {
                StopEmitter(emitter);
            }

            MoveParticles(emitter);
        }
    }

    private void MoveParticles(LanternEmitter emitter)
    {
        int count = emitter.particles.GetParticles(emitter.buffer);

        for (int i = 0; i < count; i++)
        {
            Vector3 toTarget = absorptionPoint.position - emitter.buffer[i].position;

            float distance = toTarget.magnitude;

            if (distance < 0.15f)
            {
                emitter.buffer[i].remainingLifetime = 0f;
                continue;
            }

            Vector3 direction = toTarget.normalized;

            Vector3 noise = new Vector3
                (
                Mathf.PerlinNoise(Time.time + emitter.buffer[i].randomSeed, 0f) - 0.5f,
                Mathf.PerlinNoise(Time.time + emitter.buffer[i].randomSeed, 1f) - 0.5f, 
                Mathf.PerlinNoise(Time.time + emitter.buffer[i].randomSeed, 2f) - 0.5f
                );

            Vector3 movement = direction + noise * turbulence;

            float speed = Mathf.Min(maxSpeed, particleSpeed + acceleration / (distance + 0.5f));

            emitter.buffer[i].position += movement.normalized * speed * Time.deltaTime;
        }

        emitter.particles.SetParticles(emitter.buffer, count);
    }
}
