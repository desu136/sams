import { prisma } from '../config/prisma';
import { AppError } from '../utils/errors';

/**
 * Fetches a user with assigned role names for internal authentication verification
 * by ASP.NET Core. Never expose this endpoint publicly.
 */
export async function findUserForAuthByEmail(email: string) {
  const user = await prisma.user.findUnique({
    where: { email },
    select: {
      userId: true,
      firstName: true,
      middleName: true,
      lastName: true,
      email: true,
      passwordHash: true,
      departmentId: true,
      isActive: true,
      userRoles: {
        select: {
          role: {
            select: {
              roleName: true,
            },
          },
        },
      },
    },
  });

  if (!user) {
    throw new AppError('User not found.', 404);
  }

  return {
    userId: user.userId,
    firstName: user.firstName,
    middleName: user.middleName,
    lastName: user.lastName,
    email: user.email,
    passwordHash: user.passwordHash,
    departmentId: user.departmentId,
    isActive: user.isActive,
    roles: user.userRoles.map((ur) => ur.role.roleName),
  };
}

