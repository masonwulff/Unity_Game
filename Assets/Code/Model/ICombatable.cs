public interface ICombatable
{    
    public void TakeDamage(float damage);

    public void ChangeAttack(float attack);

    public void ChangeMaxHealth(float maxHealth);

    public void ChangeSpeed(float speed);

    public void ChangeAttackSpeed(float attackSpeed);

    public void ChangeAttackRange(float attackRange);
    
    public void Heal(float amount);
}
