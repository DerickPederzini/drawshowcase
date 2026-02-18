<script>
	import { browser } from '$app/environment';
	import { goto } from '$app/navigation';
	import BorderBeam from '$lib/components/borderBeam.svelte';
	import Button from '$lib/components/button.svelte';
	import ButtonBorder from '$lib/components/buttonBorder.svelte';
	import Particles from '$lib/components/particles.svelte';
	let message = 'Login';
	let email = $state('');
	let password = $state('');

	function handleClick() {
		if (browser) {
			goto('/home');
		}
	}
</script>

<div
	class="relative flex h-screen w-screen flex-col items-center justify-center overflow-hidden rounded-lg md:shadow-xl"
>
	<Particles className="absolute -z-10 inset-0" refresh={true} />
	<div
		class="
		shadow-green
		relative
		h-fit
		w-fit
		rounded-lg
		border-4
		border-gray-700/70
		bg-gradient-to-b
		via-background
		from-bg-alt
		px-32
		py-8"
	>

		<form
			method="POST"
			action="?/login"
			class=" flex h-full w-full flex-col items-center justify-center gap-y-4"
			onsubmit={handleClick}
		>
			<span
				class="pointer-events-none bg-gradient-to-b from-indigo-1 to-indigo-2 bg-clip-text text-center text-6xl leading-none font-semibold whitespace-pre-wrap text-transparent dark:from-accent-2 dark:to-accent-1"
			>
				Drawshowcase
			</span>
			<div class="flex h-full w-full flex-col items-center justify-center">
				<label class="w-10/12 text-black">
					Email
					<input type="text" bind:value={email} placeholder="Enter your email" class="" />
				</label>
				<label class="w-10/12">
					Password
					<input
						type="text"
						bind:value={password}
						placeholder="Enter your password"
						class="bg-transparent text-black"
					/>
				</label>
			</div>

			<Button buttonText={'Login'} onClick={handleClick} />
		</form>
	</div>
</div>
