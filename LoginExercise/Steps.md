1. Create Controller for signing up
2. Create a Service for authentication
3. Create the context for interacting with DB (using ef core)
4. Once I have all the before mentioned pieces, I should be able to receive email and password through the sign-up controller
5. Hash the password and store it with salt in DB (search wether I have to do this on controller or Service Layer)
6. Once I have the sign-up controller set up I can do the next steps for login and see a protected resource
	1. set up a controller with protected (i think is [authorize] attribute in the controller)
	2. start implementing JWT for login (I have to set it up so it gives the token back in the response)