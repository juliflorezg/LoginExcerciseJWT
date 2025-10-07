1. Create Controller for signing up
2. Create a Service for authentication
3. Create the context for interacting with DB (using ef core)

		`dotnet ef migrations add InitialCreate` and then `dotnet ef database update` OR 
		`Add-Migration InitialCreate` and then `Update-Database`

4. Once I have all the before mentioned pieces, I should be able to receive email and password through the sign-up controller
5. Hash the password and store it with salt in DB (search wether I have to do this on controller or Service Layer)
6. Once I have the sign-up controller set up I can do the next steps for login and see a protected resource
	1. set up a controller with protected (i think is [authorize] attribute in the controller)
	2. start implementing JWT for login (I have to set it up so it gives the token back in the response)

	1. install JWT package

	- 1. Issuer (iss)

		Who created and signed the token.
		It identifies the authority that issued the JWT — usually your API or authentication server.
			“who printed this boarding pass?”

	2. Audience (aud)

		Who the token is meant for.
		It identifies the intended recipient of the token — often your frontend app or API.
			“which gate is this boarding pass valid for?”

	3. Claims

	The actual data stored inside the token about the user or context.
	Each claim is a key-value pair — like:
	`{
	  "sub": "12345",
	  "name": "Julian Florez",
	  "email": "julian@example.com",
	  "role": "Admin"
	}
	`
	These are embedded inside the JWT payload and can be read after decoding (they’re base64-encoded, not encrypted).

	ASP.NET uses them to know who the user is and what permissions they have.
	For example:

		sub → subject / user ID
		role → authorization roles
		email → the user’s email

	“the printed information on the ticket” — name, seat, and privileges.