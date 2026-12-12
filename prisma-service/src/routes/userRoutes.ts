import { Router } from 'express';
import { getUserForAuthByEmail } from '../controllers/userController';
import { validateBody } from '../middleware/validateRequest';
import { userLookupByEmailSchema } from '../validators/userValidator';

const router = Router();

router.post('/lookup-auth', validateBody(userLookupByEmailSchema), getUserForAuthByEmail);

export default router;

