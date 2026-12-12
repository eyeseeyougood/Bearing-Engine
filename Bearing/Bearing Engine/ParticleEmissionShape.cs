using OpenTK.Mathematics;

namespace Bearing;

public class ParticleEmissionShape3D
{
    public virtual List<ParticleEmitter3D.Particle3D> GenerateParticles(int count, Matrix4 baseModel, ParticleEmitter3D emitter)
    {
    	List<ParticleEmitter3D.Particle3D> result = new List<ParticleEmitter3D.Particle3D>();

        for (int i = 0; i < count; i++)
        {
            ParticleEmitter3D.Particle3D particle = new ParticleEmitter3D.Particle3D(Time.now);
            particle.transform.FromModel(baseModel);
            particle.transform.scale = Vector3.One * 0.1f;
            particle.velocity = new Vector3(
                Random.Shared.Next(-10,10)/10f,
                Random.Shared.Next(-10,10)/10f,
                Random.Shared.Next(-10,10)/10f
            ) * emitter.velocity;
            result.Add(particle);
        }

        return result;
    }
}

public class ParticleEmissionShape2D
{
    public virtual List<ParticleEmitter2D.Particle2D> GenerateParticles(int count, Transform2D baseTransform, ParticleEmitter2D emitter)
    {
        List<ParticleEmitter2D.Particle2D> result = new List<ParticleEmitter2D.Particle2D>();

        for (int i = 0; i < count; i++)
        {
            ParticleEmitter2D.Particle2D particle = new ParticleEmitter2D.Particle2D(Time.now);
            particle.transform.position = baseTransform.position;
            particle.transform.rotation = baseTransform.rotation;
            particle.transform.scale = Vector2.One * 0.1f;
            particle.velocity = new Vector2(
                Random.Shared.Next(-10,10)/10f,
                Random.Shared.Next(-10,10)/10f
            ) * emitter.velocity;
            result.Add(particle);
        }

        return result;
    }
}