import { prisma } from '../config/prisma';

export async function listRoles() {
  return prisma.role.findMany({
    orderBy: { roleId: 'asc' },
    select: {
      roleId: true,
      roleName: true,
    },
  });
}

