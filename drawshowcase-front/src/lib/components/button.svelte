<script lang="ts">
	export let buttonText: string;
	export let size: string;
	export let color1: string;
	export let color2: string;
	export let dir: string;
</script>

<button class="btn-f w-{size} bg-gradient-to-{dir} from-{color1} to-{color2}">{buttonText}</button>


<style>
	.btn-f{
		border: none;
	}
</style>