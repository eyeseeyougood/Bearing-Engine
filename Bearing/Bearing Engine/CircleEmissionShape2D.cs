using OpenTK.Mathematics;

namespace Bearing;

public class CircleEmissionShape2D : ParticleEmissionShape2D
{
	public float radius = 0.5f;

	public override List<ParticleEmitter2D.Particle2D> GenerateParticles(int count, Transform2D baseTransform, ParticleEmitter2D emitter)
    {
    	List<ParticleEmitter2D.Particle2D> result = new List<ParticleEmitter2D.Particle2D>();

        for (int i = 0; i < count; i++)
        {
            ParticleEmitter2D.Particle2D particle = new ParticleEmitter2D.Particle2D(Time.now);
            particle.transform.position = baseTransform.position;
            particle.transform.scale = baseTransform.scale;
            particle.transform.rotation = baseTransform.rotation;

            float angle = Random.Shared.Next(0,100)/100f * 360f;
            float dist = Random.Shared.Next(0,100)/100f * radius;
            particle.transform.position += new Vector2(
            	MathF.Sin(angle * MathHelper.DegToRad),
                MathF.Cos(angle * MathHelper.DegToRad)
            ) * dist;
            particle.transform.scale = Vector2.One * 0.1f;
            particle.velocity = new Vector2(
                Random.Shared.Next(-10,10)/10f,
                Random.Shared.Next(-10,10)/10f
            ) * emitter.velocity;
            particle.lifetime = emitter.lifetime;
            result.Add(particle);
        }

        return result;
    }
}