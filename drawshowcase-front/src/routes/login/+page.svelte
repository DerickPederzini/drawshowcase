<script>
	import BorderBeam from '$lib/components/borderBeam.svelte';
	import Button from '$lib/components/button.svelte';
	import Particles from '$lib/components/particles.svelte';
	// Scroll below to see the original Component code
	let message = 'Login!';
	let email = $state('');
	let password = $state('');
</script>

<div
	class="relative flex h-screen w-screen flex-col items-center justify-center overflow-hidden rounded-lg md:shadow-xl"
>
	<Particles className="absolute -z-10 inset-0" refresh={true} />
	<div class="h-1/2 w-1/2 bg-gradient-to-r from-sageGreen to-indigo-2 p-1 rounded-lg">
		<div class="h-full w-full bg-gradient-to-b from-background2 to-gray-800 rounded-lg">
			<form
				method="POST"
				action="?/login"
				class=" flex h-full w-full flex-col items-center justify-center"
			>
				<span
					class="pointer-events-none bg-gradient-to-b from-indigo-1 to-indigo-2 bg-clip-text text-center text-8xl leading-none font-semibold whitespace-pre-wrap text-transparent dark:from-sageGreen dark:to-indigo-2"
				>
					Drawshowcase
				</span>
				<label class="w-1/2 text-black">
					Email
					<input type="text" bind:value={email} placeholder="Enter your email" class="" />
				</label>
				<label class="w-1/2">
					Password
					<input
						type="text"
						bind:value={password}
						placeholder="Enter your password"
						class="bg-transparent text-black"
					/>
				</label>
				<Button buttonText={message}></Button>
			</form>
		</div>
	</div>
</div>

<style>
	.child-container {
		border-radius: calc(3.5rem - 1px);
	}
</style>
