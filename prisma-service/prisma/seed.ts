import { PrismaClient } from '@prisma/client';

const prisma = new PrismaClient();

const INITIAL_ROLES = [
  'System Administrator',
  'Department Head',
  'Instructor',
] as const;

async function main(): Promise<void> {
  console.log('Seeding initial SAMS roles...');

  for (const roleName of INITIAL_ROLES) {
    await prisma.role.upsert({
      where: { roleName },
      update: {},
      create: { roleName },
    });
  }

  console.log(`Seeded ${INITIAL_ROLES.length} roles successfully.`);
}

main()
  .catch((error) => {
    console.error('Failed to seed SAMS database:', error);
    process.exitCode = 1;
  })
  .finally(async () => {
    await prisma.$disconnect();
  });

